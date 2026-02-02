using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Web.Hubs;

public class ScoreboardHub : Hub
{
    private readonly AppDbContext _db;
    private readonly ScoringService _scoringService;

    public ScoreboardHub(AppDbContext db, ScoringService scoringService)
    {
        _db = db;
        _scoringService = scoringService;
    }

    public async Task JoinScoreboard(int leagueId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"league-{leagueId}");
        await SendScoreUpdate(leagueId);
    }

    public async Task RequestUpdate(int leagueId)
    {
        await SendScoreUpdate(leagueId);
    }

    private async Task SendScoreUpdate(int leagueId)
    {
        var league = await _db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == leagueId);

        if (league == null) return;

        // Fetch all roster slots for the league in one query (avoids N+1)
        var allRosterSlots = await _db.RosterSlots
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

        // Sort by score descending
        standings = standings
            .OrderByDescending(s => s.totalScore)
            .ToList();

        await Clients.Group($"league-{leagueId}").SendAsync("ScoreUpdate", standings);
    }

    // Called from Admin Stats page to broadcast updates
    public async Task BroadcastScoreUpdate(int leagueId)
    {
        await SendScoreUpdate(leagueId);
    }
}
