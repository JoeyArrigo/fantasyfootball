using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Pages;

[Authorize]
public class DraftModel : PageModel
{
    private readonly UserManager<Team> _userManager;
    private readonly SignInManager<Team> _signInManager;
    private readonly AppDbContext _db;

    public DraftModel(
        UserManager<Team> userManager,
        SignInManager<Team> signInManager,
        AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    public Team? CurrentTeam { get; set; }
    public League? League { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        CurrentTeam = await _userManager.GetUserAsync(User);
        if (CurrentTeam == null)
        {
            return RedirectToPage("/Index");
        }

        League = await _db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == CurrentTeam.LeagueId);

        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
