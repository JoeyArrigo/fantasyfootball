using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Services;

public class StatsSyncService
{
    private readonly AppDbContext _db;
    private readonly ScoringService _scoringService;
    private readonly ILogger<StatsSyncService> _logger;

    public StatsSyncService(AppDbContext db, ScoringService scoringService, ILogger<StatsSyncService> logger)
    {
        _db = db;
        _scoringService = scoringService;
        _logger = logger;
    }

    public async Task SyncGameStatsAsync(GameStatistics stats)
    {
        if (stats.Statistics == null) return;

        var players = await _db.NflPlayers.ToListAsync();
        var defenses = await _db.NflDefenses.ToListAsync();

        // Build lookup by SportsRadarId for O(1) matching
        var playerById = players
            .Where(p => !string.IsNullOrEmpty(p.SportsRadarId))
            .ToDictionary(p => p.SportsRadarId!, p => p);

        // Build lookup by name for fallback matching
        var playerByName = players.ToDictionary(p => p.Name, p => p);

        // Process both teams
        if (stats.Statistics.Home != null)
        {
            SyncTeamStats(stats.Statistics.Home, playerById, playerByName, defenses, stats.Summary?.Away?.Points ?? 0);
        }

        if (stats.Statistics.Away != null)
        {
            SyncTeamStats(stats.Statistics.Away, playerById, playerByName, defenses, stats.Summary?.Home?.Points ?? 0);
        }

        await _db.SaveChangesAsync();
    }

    private void SyncTeamStats(TeamStats teamStats, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName, List<NflDefense> defenses, int opponentPoints)
    {
        // Sync player stats
        SyncRushingStats(teamStats.Rushing, playerById, playerByName);
        SyncReceivingStats(teamStats.Receiving, playerById, playerByName);
        SyncPassingStats(teamStats.Passing, playerById, playerByName);
        SyncFumbleStats(teamStats.Fumbles, playerById, playerByName);
        SyncFieldGoalStats(teamStats.FieldGoals, playerById, playerByName);
        SyncExtraPointStats(teamStats.ExtraPoints, playerById, playerByName);

        // Sync defense stats
        SyncDefenseStats(teamStats, defenses, opponentPoints);
    }

    private NflPlayer? FindPlayer(string sportsRadarId, string name,
        Dictionary<string, NflPlayer> playerById, Dictionary<string, NflPlayer> playerByName)
    {
        // Try SportsRadarId first
        if (playerById.TryGetValue(sportsRadarId, out var player))
        {
            return player;
        }

        // Fallback to name match
        if (playerByName.TryGetValue(name, out player))
        {
            // Backfill SportsRadarId for next time
            if (string.IsNullOrEmpty(player.SportsRadarId))
            {
                player.SportsRadarId = sportsRadarId;
                _logger.LogInformation("Backfilled SportsRadarId {Id} for player {Name}", sportsRadarId, name);
            }
            return player;
        }

        return null;
    }

    private void SyncRushingStats(RushingStats? rushing, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (rushing?.Players == null) return;

        foreach (var apiPlayer in rushing.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.RushYards = apiPlayer.Yards;
            player.RushTDs = apiPlayer.Touchdowns;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncReceivingStats(ReceivingStats? receiving, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (receiving?.Players == null) return;

        foreach (var apiPlayer in receiving.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.Receptions = apiPlayer.Receptions;
            player.RecYards = apiPlayer.Yards;
            player.RecTDs = apiPlayer.Touchdowns;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncPassingStats(PassingStats? passing, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (passing?.Players == null) return;

        foreach (var apiPlayer in passing.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.PassYards = apiPlayer.Yards;
            player.PassTDs = apiPlayer.Touchdowns;
            player.Interceptions = apiPlayer.Interceptions;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncFumbleStats(FumbleStats? fumbles, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (fumbles?.Players == null) return;

        foreach (var apiPlayer in fumbles.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.FumblesLost = apiPlayer.LostFumbles;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncFieldGoalStats(FieldGoalStats? fieldGoals, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (fieldGoals?.Players == null) return;

        foreach (var apiPlayer in fieldGoals.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.FieldGoalsMade = apiPlayer.Made;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncExtraPointStats(ExtraPointStats? extraPoints, Dictionary<string, NflPlayer> playerById,
        Dictionary<string, NflPlayer> playerByName)
    {
        if (extraPoints?.Kicks?.Players == null) return;

        foreach (var apiPlayer in extraPoints.Kicks.Players)
        {
            var player = FindPlayer(apiPlayer.Id, apiPlayer.Name, playerById, playerByName);
            if (player == null) continue;

            player.ExtraPointsMade = apiPlayer.Made;
            player.FantasyPoints = _scoringService.CalculatePlayerScore(player);
        }
    }

    private void SyncDefenseStats(TeamStats teamStats, List<NflDefense> defenses, int opponentPoints)
    {
        var defense = defenses.FirstOrDefault(d => d.TeamAlias == teamStats.Alias);
        if (defense == null)
        {
            _logger.LogWarning("Defense not found for team alias {Alias}", teamStats.Alias);
            return;
        }

        defense.PointsAllowed = opponentPoints;

        if (teamStats.Defense?.Totals != null)
        {
            defense.Sacks = (int)teamStats.Defense.Totals.Sacks;
            defense.Interceptions = teamStats.Defense.Totals.Interceptions;
            defense.FumblesRecovered = teamStats.Defense.Totals.FumbleRecoveries;
        }

        // Defensive TDs come from int_returns and fumble return TDs
        var intReturnTDs = teamStats.IntReturns?.Totals?.Touchdowns ?? 0;
        defense.DefensiveTDs = intReturnTDs; // fumble return TDs would need additional parsing

        defense.FantasyPoints = _scoringService.CalculateDefenseScore(defense);
    }
}
