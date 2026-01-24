using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Pages.Admin;

public class StatsModel : PageModel
{
    private readonly AppDbContext _db;

    public StatsModel(AppDbContext db)
    {
        _db = db;
    }

    public List<NflPlayer> Players { get; set; } = [];
    public List<NflDefense> Defenses { get; set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        Players = await _db.NflPlayers.OrderBy(p => p.NflTeam).ThenBy(p => p.Position).ToListAsync();
        Defenses = await _db.NflDefenses.OrderBy(d => d.NflTeam).ToListAsync();
    }

    public async Task<IActionResult> OnPostUpdatePlayerAsync(
        int playerId,
        int passYards,
        int passTDs,
        int interceptions,
        int rushYards,
        int rushTDs,
        int receptions,
        int recYards,
        int recTDs,
        int fumblesLost,
        int fieldGoalsMade,
        int extraPointsMade)
    {
        var player = await _db.NflPlayers.FindAsync(playerId);
        if (player == null)
        {
            StatusMessage = "Player not found.";
            return RedirectToPage();
        }

        player.PassYards = passYards;
        player.PassTDs = passTDs;
        player.Interceptions = interceptions;
        player.RushYards = rushYards;
        player.RushTDs = rushTDs;
        player.Receptions = receptions;
        player.RecYards = recYards;
        player.RecTDs = recTDs;
        player.FumblesLost = fumblesLost;
        player.FieldGoalsMade = fieldGoalsMade;
        player.ExtraPointsMade = extraPointsMade;

        await _db.SaveChangesAsync();

        StatusMessage = $"Updated stats for {player.Name}.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateDefenseAsync(
        int defenseId,
        int pointsAllowed,
        int sacks,
        int defenseInterceptions,
        int fumblesRecovered,
        int defensiveTDs,
        int safeties)
    {
        var defense = await _db.NflDefenses.FindAsync(defenseId);
        if (defense == null)
        {
            StatusMessage = "Defense not found.";
            return RedirectToPage();
        }

        defense.PointsAllowed = pointsAllowed;
        defense.Sacks = sacks;
        defense.Interceptions = defenseInterceptions;
        defense.FumblesRecovered = fumblesRecovered;
        defense.DefensiveTDs = defensiveTDs;
        defense.Safeties = safeties;

        await _db.SaveChangesAsync();

        StatusMessage = $"Updated stats for {GetTeamName(defense.NflTeam)} Defense.";
        return RedirectToPage();
    }

    private string GetTeamName(NflTeam team) => team switch
    {
        NflTeam.LAR => "Rams",
        NflTeam.SEA => "Seahawks",
        NflTeam.NE => "Patriots",
        NflTeam.DEN => "Broncos",
        _ => team.ToString()
    };
}
