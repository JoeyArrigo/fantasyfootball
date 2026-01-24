using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Pages;

public class DebugModel : PageModel
{
    private readonly AppDbContext _db;

    public DebugModel(AppDbContext db)
    {
        _db = db;
    }

    public List<League> Leagues { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
    public List<RosterSlot> RosterSlots { get; set; } = [];

    public async Task OnGetAsync()
    {
        Leagues = await _db.Leagues.Include(l => l.Teams).ToListAsync();
        Teams = await _db.Users.ToListAsync();
        RosterSlots = await _db.RosterSlots
            .Include(r => r.Team)
            .Include(r => r.NflPlayer)
            .Include(r => r.NflDefense)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        // Delete all roster slots, teams, and leagues
        _db.RosterSlots.RemoveRange(_db.RosterSlots);

        // Delete all users (teams)
        var users = await _db.Users.ToListAsync();
        _db.Users.RemoveRange(users);

        // Delete all leagues
        _db.Leagues.RemoveRange(_db.Leagues);

        await _db.SaveChangesAsync();

        return RedirectToPage();
    }
}
