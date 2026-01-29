using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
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

        var standings = new List<object>();

        foreach (var team in league.Teams)
        {
            var rosterSlots = slotsByTeam.GetValueOrDefault(team.Id) ?? [];

            var roster = rosterSlots.Select(slot => new
            {
                slotId = slot.Id,
                position = slot.Position.ToString(),
                playerName = slot.NflPlayer?.Name ?? (slot.NflDefense != null ? $"{slot.NflDefense.NflTeam} DST" : "Empty"),
                score = slot.NflPlayer?.FantasyPoints ?? slot.NflDefense?.FantasyPoints ?? 0m
            }).ToList();

            var totalScore = roster.Sum(r => r.score);

            standings.Add(new
            {
                teamId = team.Id,
                teamName = team.UserName,
                totalScore,
                roster
            });
        }

        // Sort by score descending
        standings = standings
            .OrderByDescending(s => ((dynamic)s).totalScore)
            .ToList();

        await Clients.Group($"league-{leagueId}").SendAsync("ScoreUpdate", standings);
    }

    // Called from Admin Stats page to broadcast updates
    public async Task BroadcastScoreUpdate(int leagueId)
    {
        await SendScoreUpdate(leagueId);
    }
}
