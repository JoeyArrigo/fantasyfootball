using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Web.Pages;

public class ScoreboardModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly ScoringService _scoringService;

    public ScoreboardModel(AppDbContext db, ScoringService scoringService)
    {
        _db = db;
        _scoringService = scoringService;
    }

    public List<TeamScore> Standings { get; set; } = [];
    public League? League { get; set; }

    public class TeamScore
    {
        public required Team Team { get; set; }
        public decimal TotalScore { get; set; }
        public decimal TotalProjected { get; set; }
        public List<RosterSlotScore> RosterSlots { get; set; } = [];
    }

    public class RosterSlotScore
    {
        public required RosterSlot Slot { get; set; }
        public decimal Score { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int? leagueId)
    {
        // Find the league (use first completed league if not specified)
        League = leagueId.HasValue
            ? await _db.Leagues.Include(l => l.Teams).FirstOrDefaultAsync(l => l.Id == leagueId)
            : await _db.Leagues.Include(l => l.Teams)
                .OrderByDescending(l => l.DraftComplete)
                .ThenByDescending(l => l.Id)
                .FirstOrDefaultAsync();

        if (League == null)
        {
            return Page();
        }

        // Calculate scores for each team
        foreach (var team in League.Teams)
        {
            var rosterSlots = await _db.RosterSlots
                .Include(rs => rs.NflPlayer)
                .Include(rs => rs.NflDefense)
                .Where(rs => rs.TeamId == team.Id)
                .OrderBy(rs => rs.PickNumber)
                .ToListAsync();

            var teamScore = new TeamScore
            {
                Team = team,
                TotalScore = 0
            };

            foreach (var slot in rosterSlots)
            {
                decimal slotScore = 0;
                decimal slotProjected = 0;

                if (slot.NflPlayer != null)
                {
                    slotScore = _scoringService.CalculatePlayerScore(slot.NflPlayer);
                    slotProjected = slot.NflPlayer.ProjectedPoints;
                }
                else if (slot.NflDefense != null)
                {
                    slotScore = _scoringService.CalculateDefenseScore(slot.NflDefense);
                    slotProjected = slot.NflDefense.ProjectedPoints;
                }

                teamScore.RosterSlots.Add(new RosterSlotScore
                {
                    Slot = slot,
                    Score = slotScore
                });

                teamScore.TotalScore += slotScore;
                teamScore.TotalProjected += slotProjected;
            }

            Standings.Add(teamScore);
        }

        // Sort by total score descending
        Standings = Standings.OrderByDescending(s => s.TotalScore).ToList();

        return Page();
    }
}
