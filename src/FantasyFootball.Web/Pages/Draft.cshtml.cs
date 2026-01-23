using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Web.Pages;

[Authorize]
public class DraftModel : PageModel
{
    private readonly UserManager<Team> _userManager;
    private readonly SignInManager<Team> _signInManager;
    private readonly AppDbContext _db;
    private readonly DraftService _draftService;

    public DraftModel(
        UserManager<Team> userManager,
        SignInManager<Team> signInManager,
        AppDbContext db,
        DraftService draftService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _draftService = draftService;
    }

    public Team? CurrentTeam { get; set; }
    public League? League { get; set; }
    public List<NflPlayer> AvailablePlayers { get; set; } = [];
    public List<NflDefense> AvailableDefenses { get; set; } = [];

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

        if (League == null)
        {
            return RedirectToPage("/Index");
        }

        // Load available players and defenses
        AvailablePlayers = await _draftService.GetAvailablePlayersAsync(League.Id);
        AvailableDefenses = await _draftService.GetAvailableDefensesAsync(League.Id);

        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
