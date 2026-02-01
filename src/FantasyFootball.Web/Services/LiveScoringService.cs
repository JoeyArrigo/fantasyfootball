using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using FantasyFootball.Web.Configuration;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Hubs;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Services;

public class LiveScoringService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly LiveScoringOptions _options;
    private readonly IHubContext<ScoreboardHub> _hubContext;
    private readonly ILogger<LiveScoringService> _logger;

    public LiveScoringService(
        IServiceProvider serviceProvider,
        IOptions<LiveScoringOptions> options,
        IHubContext<ScoreboardHub> hubContext,
        ILogger<LiveScoringService> logger)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("LiveScoringService started. Monitoring {GameCount} games", _options.Games.Count);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollActiveGamesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in polling loop");
            }

            await Task.Delay(TimeSpan.FromSeconds(_options.PollingIntervalSeconds), stoppingToken);
        }
    }

    private async Task PollActiveGamesAsync(CancellationToken stoppingToken)
    {
        var now = DateTime.UtcNow;
        var activeGames = GetActiveGames(now);

        if (activeGames.Count == 0)
        {
            return;
        }

        _logger.LogDebug("Polling {GameCount} active games", activeGames.Count);

        using var scope = _serviceProvider.CreateScope();
        var sportsRadarClient = scope.ServiceProvider.GetRequiredService<SportsRadarClient>();
        var statsSyncService = scope.ServiceProvider.GetRequiredService<StatsSyncService>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        foreach (var game in activeGames)
        {
            if (stoppingToken.IsCancellationRequested) break;

            var stats = await sportsRadarClient.GetGameStatsAsync(game.GameId);
            if (stats != null)
            {
                await statsSyncService.SyncGameStatsAsync(stats);
                _logger.LogDebug("Synced stats for game {GameId}", game.GameId);
            }
        }

        // Broadcast updates to all leagues
        await BroadcastToAllLeaguesAsync(db);
    }

    private List<GameConfig> GetActiveGames(DateTime now)
    {
        var buffer = TimeSpan.FromMinutes(_options.PreGameBufferMinutes);
        var gameWindow = TimeSpan.FromHours(4); // Typical NFL game length

        return _options.Games
            .Where(g =>
            {
                var start = g.StartTimeUtc - buffer;
                var end = g.StartTimeUtc + gameWindow;
                return now >= start && now <= end;
            })
            .ToList();
    }

    private async Task BroadcastToAllLeaguesAsync(AppDbContext db)
    {
        var leagueIds = await db.Leagues.Select(l => l.Id).ToListAsync();

        foreach (var leagueId in leagueIds)
        {
            await BroadcastScoreUpdateAsync(db, leagueId);
        }
    }

    private async Task BroadcastScoreUpdateAsync(AppDbContext db, int leagueId)
    {
        var league = await db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == leagueId);

        if (league == null) return;

        // Fetch all roster slots for the league in one query (avoids N+1)
        var allRosterSlots = await db.RosterSlots
            .Include(rs => rs.NflPlayer)
            .Include(rs => rs.NflDefense)
            .Where(rs => rs.Team.LeagueId == leagueId)
            .ToListAsync();

        var slotsByTeam = allRosterSlots
            .GroupBy(rs => rs.TeamId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var standings = new List<TeamStandingDto>();

        foreach (var team in league.Teams)
        {
            var rosterSlots = slotsByTeam.GetValueOrDefault(team.Id) ?? [];

            var roster = rosterSlots.Select(slot => new RosterSlotDto(
                slot.Id,
                slot.Position.ToString(),
                slot.NflPlayer?.Name ?? (slot.NflDefense != null ? $"{slot.NflDefense.NflTeam} DST" : "Empty"),
                slot.NflPlayer?.NflTeam.ToString() ?? slot.NflDefense?.NflTeam.ToString(),
                slot.NflPlayer?.FantasyPoints ?? slot.NflDefense?.FantasyPoints ?? 0m,
                slot.NflPlayer?.ProjectedPoints ?? slot.NflDefense?.ProjectedPoints ?? 0m
            )).ToList();

            var totalScore = roster.Sum(r => r.score);
            var totalProjectedPoints = roster.Sum(r => r.projectedPoints);

            standings.Add(new TeamStandingDto(team.Id, team.UserName ?? "Unknown", totalScore, totalProjectedPoints, roster));
        }

        standings = standings
            .OrderByDescending(s => s.totalScore)
            .ToList();

        await _hubContext.Clients.Group($"league-{leagueId}").SendAsync("ScoreUpdate", standings);
    }
}
