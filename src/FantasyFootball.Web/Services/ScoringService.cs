using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Services;

public class ScoringService
{
    private readonly AppDbContext _db;

    public ScoringService(AppDbContext db)
    {
        _db = db;
    }

    // PPR Scoring Constants
    private const decimal PointsPerPassYard = 0.04m;
    private const decimal PointsPerPassTD = 4.0m;
    private const decimal PointsPerInterception = -2.0m;
    private const decimal PointsPerRushYard = 0.1m;
    private const decimal PointsPerRushTD = 6.0m;
    private const decimal PointsPerReception = 1.0m; // PPR
    private const decimal PointsPerRecYard = 0.1m;
    private const decimal PointsPerRecTD = 6.0m;
    private const decimal PointsPerFumbleLost = -2.0m;
    private const decimal PointsPerFieldGoal = 3.0m;
    private const decimal PointsPerExtraPoint = 1.0m;

    // DST Scoring Constants
    private const decimal PointsPerSack = 1.0m;
    private const decimal PointsPerTurnover = 2.0m;
    private const decimal PointsPerDefensiveTD = 6.0m;
    private const decimal PointsPerSafety = 2.0m;

    public decimal CalculatePlayerScore(NflPlayer player)
    {
        decimal score = 0;

        // Passing stats
        score += player.PassYards * PointsPerPassYard;
        score += player.PassTDs * PointsPerPassTD;
        score += player.Interceptions * PointsPerInterception;

        // Rushing stats
        score += player.RushYards * PointsPerRushYard;
        score += player.RushTDs * PointsPerRushTD;

        // Receiving stats (PPR)
        score += player.Receptions * PointsPerReception;
        score += player.RecYards * PointsPerRecYard;
        score += player.RecTDs * PointsPerRecTD;

        // Turnovers
        score += player.FumblesLost * PointsPerFumbleLost;

        // Kicking stats
        score += player.FieldGoalsMade * PointsPerFieldGoal;
        score += player.ExtraPointsMade * PointsPerExtraPoint;

        return score;
    }

    public decimal CalculateDefenseScore(NflDefense defense)
    {
        decimal score = 0;

        // Points allowed tiers
        score += defense.PointsAllowed switch
        {
            0 => 10.0m,           // Shutout
            <= 6 => 7.0m,         // 1-6 points
            <= 13 => 4.0m,        // 7-13 points
            <= 20 => 1.0m,        // 14-20 points
            <= 27 => 0.0m,        // 21-27 points
            _ => -4.0m            // 28+ points
        };

        // Defensive plays
        score += defense.Sacks * PointsPerSack;
        score += defense.Interceptions * PointsPerTurnover;
        score += defense.FumblesRecovered * PointsPerTurnover;
        score += defense.DefensiveTDs * PointsPerDefensiveTD;
        score += defense.Safeties * PointsPerSafety;

        return score;
    }

    public async Task<decimal> CalculateTeamScoreAsync(string teamId)
    {
        var rosterSlots = await _db.RosterSlots
            .Include(rs => rs.NflPlayer)
            .Include(rs => rs.NflDefense)
            .Where(rs => rs.TeamId == teamId)
            .ToListAsync();

        decimal totalScore = 0;

        foreach (var slot in rosterSlots)
        {
            if (slot.NflPlayer != null)
            {
                totalScore += CalculatePlayerScore(slot.NflPlayer);
            }
            else if (slot.NflDefense != null)
            {
                totalScore += CalculateDefenseScore(slot.NflDefense);
            }
        }

        return totalScore;
    }
}
