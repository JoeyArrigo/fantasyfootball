using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Services;

public class DraftService
{
    private readonly AppDbContext _db;

    // Roster: QB, RB, WR, TE, FLEX, K, DST
    private const int RosterSlotsPerTeam = 7;

    public DraftService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<NflPlayer>> GetAvailablePlayersAsync(int leagueId)
    {
        var draftedPlayerIds = await _db.RosterSlots
            .Where(rs => rs.Team.LeagueId == leagueId && rs.NflPlayerId != null)
            .Select(rs => rs.NflPlayerId!.Value)
            .ToListAsync();

        return await _db.NflPlayers
            .Where(p => !draftedPlayerIds.Contains(p.Id))
            .OrderByDescending(p => p.ProjectedPoints)
            .ToListAsync();
    }

    public async Task<List<NflDefense>> GetAvailableDefensesAsync(int leagueId)
    {
        var draftedDefenseIds = await _db.RosterSlots
            .Where(rs => rs.Team.LeagueId == leagueId && rs.NflDefenseId != null)
            .Select(rs => rs.NflDefenseId!.Value)
            .ToListAsync();

        return await _db.NflDefenses
            .Where(d => !draftedDefenseIds.Contains(d.Id))
            .OrderByDescending(d => d.ProjectedPoints)
            .ToListAsync();
    }

    public string GetCurrentPickerTeamId(League league, int pickNumber)
    {
        var draftOrder = JsonSerializer.Deserialize<List<string>>(league.DraftOrder) ?? [];
        if (draftOrder.Count == 0) return string.Empty;

        int teamCount = draftOrder.Count;
        int round = (pickNumber - 1) / teamCount;
        int positionInRound = (pickNumber - 1) % teamCount;

        // Snake draft: odd rounds go forward, even rounds go backward
        bool isReverseRound = round % 2 == 1;
        int index = isReverseRound ? (teamCount - 1 - positionInRound) : positionInRound;

        return draftOrder[index];
    }

    public async Task<PickResult> MakePickAsync(int leagueId, string teamId, int playerId, Position slotPosition)
    {
        var league = await _db.Leagues.FindAsync(leagueId);
        if (league == null)
            return new PickResult { Success = false, ErrorMessage = "League not found" };

        // Check if it's this team's turn
        var currentPickerTeamId = GetCurrentPickerTeamId(league, league.CurrentPick);
        if (currentPickerTeamId != teamId)
            return new PickResult { Success = false, ErrorMessage = "It's not your turn to pick" };

        var player = await _db.NflPlayers.FindAsync(playerId);
        if (player == null)
            return new PickResult { Success = false, ErrorMessage = "Player not found" };

        // Check if player already drafted
        var alreadyDrafted = await _db.RosterSlots
            .AnyAsync(rs => rs.Team.LeagueId == leagueId && rs.NflPlayerId == playerId);
        if (alreadyDrafted)
            return new PickResult { Success = false, ErrorMessage = "Player already drafted" };

        // Validate position eligibility
        if (!IsPositionEligible(player.Position, slotPosition))
            return new PickResult { Success = false, ErrorMessage = $"Cannot draft {player.Position} into {slotPosition} position slot" };

        // Make the pick
        var rosterSlot = new RosterSlot
        {
            TeamId = teamId,
            Position = slotPosition,
            NflPlayerId = playerId,
            PickNumber = league.CurrentPick
        };

        _db.RosterSlots.Add(rosterSlot);
        league.CurrentPick++;

        // Check if draft is complete
        var teamCount = JsonSerializer.Deserialize<List<string>>(league.DraftOrder)?.Count ?? 0;
        if (league.CurrentPick > teamCount * RosterSlotsPerTeam)
        {
            league.DraftComplete = true;
        }

        await _db.SaveChangesAsync();

        return new PickResult
        {
            Success = true,
            RosterSlot = rosterSlot,
            Player = player
        };
    }

    public async Task<PickResult> MakeDefensePickAsync(int leagueId, string teamId, int defenseId)
    {
        var league = await _db.Leagues.FindAsync(leagueId);
        if (league == null)
            return new PickResult { Success = false, ErrorMessage = "League not found" };

        var currentPickerTeamId = GetCurrentPickerTeamId(league, league.CurrentPick);
        if (currentPickerTeamId != teamId)
            return new PickResult { Success = false, ErrorMessage = "It's not your turn to pick" };

        var defense = await _db.NflDefenses.FindAsync(defenseId);
        if (defense == null)
            return new PickResult { Success = false, ErrorMessage = "Defense not found" };

        var alreadyDrafted = await _db.RosterSlots
            .AnyAsync(rs => rs.Team.LeagueId == leagueId && rs.NflDefenseId == defenseId);
        if (alreadyDrafted)
            return new PickResult { Success = false, ErrorMessage = "Defense already drafted" };

        var rosterSlot = new RosterSlot
        {
            TeamId = teamId,
            Position = Position.DST,
            NflDefenseId = defenseId,
            PickNumber = league.CurrentPick
        };

        _db.RosterSlots.Add(rosterSlot);
        league.CurrentPick++;

        var teamCount = JsonSerializer.Deserialize<List<string>>(league.DraftOrder)?.Count ?? 0;
        if (league.CurrentPick > teamCount * RosterSlotsPerTeam)
        {
            league.DraftComplete = true;
        }

        await _db.SaveChangesAsync();

        return new PickResult
        {
            Success = true,
            RosterSlot = rosterSlot,
            Defense = defense
        };
    }

    private static bool IsPositionEligible(Position playerPosition, Position slotPosition)
    {
        // Exact match always works
        if (playerPosition == slotPosition)
            return true;

        // FLEX can accept RB, WR, or TE
        if (slotPosition == Position.FLEX)
            return playerPosition is Position.RB or Position.WR or Position.TE;

        return false;
    }

    public async Task StartDraftAsync(int leagueId)
    {
        var league = await _db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == leagueId);

        if (league == null || league.Teams.Count != 4)
            return;

        // Randomize draft order
        var teamIds = league.Teams.Select(t => t.Id).ToList();
        var random = new Random();
        teamIds = teamIds.OrderBy(_ => random.Next()).ToList();

        league.DraftOrder = JsonSerializer.Serialize(teamIds);
        league.DraftStarted = true;
        league.CurrentPick = 1;

        // Assign draft positions
        for (int i = 0; i < teamIds.Count; i++)
        {
            var team = league.Teams.First(t => t.Id == teamIds[i]);
            team.DraftPosition = i + 1;
        }

        await _db.SaveChangesAsync();
    }
}

public class PickResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public RosterSlot? RosterSlot { get; set; }
    public NflPlayer? Player { get; set; }
    public NflDefense? Defense { get; set; }
}
