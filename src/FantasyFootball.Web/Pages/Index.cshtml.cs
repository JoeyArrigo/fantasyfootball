using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Pages;

public class IndexModel : PageModel
{
    private readonly UserManager<Team> _userManager;
    private readonly SignInManager<Team> _signInManager;
    private readonly AppDbContext _db;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        UserManager<Team> userManager,
        SignInManager<Team> signInManager,
        AppDbContext db,
        ILogger<IndexModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _logger = logger;
    }

    public string? ErrorMessage { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Draft");
        }
        return Page();
    }

    public async Task<IActionResult> OnPostRegisterAsync(string teamName, string password)
    {
        if (string.IsNullOrWhiteSpace(teamName) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "Team name and password are required.";
            return Page();
        }

        // Check if team name already exists
        var existingUser = await _userManager.FindByNameAsync(teamName);
        if (existingUser != null)
        {
            ErrorMessage = "Team name already taken. Please choose another.";
            return Page();
        }

        // Find or create a league with less than 4 teams
        var league = await _db.Leagues
            .Include(l => l.Teams)
            .Where(l => !l.DraftStarted && l.Teams.Count < 4)
            .FirstOrDefaultAsync();

        if (league == null)
        {
            league = new League();
            _db.Leagues.Add(league);
            await _db.SaveChangesAsync();
        }

        // Create the team/user
        var team = new Team
        {
            UserName = teamName,
            LeagueId = league.Id,
            DraftPosition = league.Teams.Count + 1
        };

        var result = await _userManager.CreateAsync(team, password);
        if (!result.Succeeded)
        {
            ErrorMessage = string.Join(" ", result.Errors.Select(e => e.Description));
            return Page();
        }

        // Sign in the user
        await _signInManager.SignInAsync(team, isPersistent: true);

        _logger.LogInformation("Team {TeamName} registered and joined league {LeagueId}", teamName, league.Id);

        return RedirectToPage("/Draft");
    }

    public async Task<IActionResult> OnPostLoginAsync(string teamName, string password)
    {
        if (string.IsNullOrWhiteSpace(teamName) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "Team name and password are required.";
            return Page();
        }

        var result = await _signInManager.PasswordSignInAsync(teamName, password, isPersistent: true, lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            ErrorMessage = "Invalid team name or password.";
            return Page();
        }

        return RedirectToPage("/Draft");
    }
}
