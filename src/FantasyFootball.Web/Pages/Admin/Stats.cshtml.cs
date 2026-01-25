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

    public async Task OnGetAsync()
    {
        Players = await _db.NflPlayers
            .OrderBy(p => p.NflTeam)
            .ThenBy(p => p.Position)
            .ThenBy(p => p.Name)
            .ToListAsync();

        Defenses = await _db.NflDefenses
            .OrderBy(d => d.NflTeam)
            .ToListAsync();
    }
}
