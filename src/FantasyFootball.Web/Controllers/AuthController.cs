using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Team> _userManager;
    private readonly SignInManager<Team> _signInManager;
    private readonly AppDbContext _db;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<Team> userManager,
        SignInManager<Team> signInManager,
        AppDbContext db,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _logger = logger;
    }

    public record LoginRequest(string TeamName, string Password);
    public record RegisterRequest(string TeamName, string Password);
    public record AuthResponse(string TeamId, string TeamName, int? LeagueId, int DraftPosition);
    public record ErrorResponse(string Error);

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        var team = await _userManager.GetUserAsync(User);
        if (team == null)
        {
            return Unauthorized();
        }

        return Ok(new AuthResponse(team.Id, team.UserName ?? "", team.LeagueId, team.DraftPosition));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TeamName) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new ErrorResponse("Team name and password are required."));
        }

        var result = await _signInManager.PasswordSignInAsync(
            request.TeamName,
            request.Password,
            isPersistent: true,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            return BadRequest(new ErrorResponse("Invalid team name or password."));
        }

        var team = await _userManager.FindByNameAsync(request.TeamName);
        if (team == null)
        {
            return BadRequest(new ErrorResponse("Team not found."));
        }

        _logger.LogInformation("Team {TeamName} logged in", request.TeamName);
        return Ok(new AuthResponse(team.Id, team.UserName ?? "", team.LeagueId, team.DraftPosition));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TeamName) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new ErrorResponse("Team name and password are required."));
        }

        // Check if team name already exists
        var existingUser = await _userManager.FindByNameAsync(request.TeamName);
        if (existingUser != null)
        {
            return BadRequest(new ErrorResponse("Team name already taken. Please choose another."));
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
            UserName = request.TeamName,
            LeagueId = league.Id,
            DraftPosition = league.Teams.Count + 1
        };

        var result = await _userManager.CreateAsync(team, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            return BadRequest(new ErrorResponse(errors));
        }

        // Sign in the user
        await _signInManager.SignInAsync(team, isPersistent: true);

        _logger.LogInformation("Team {TeamName} registered and joined league {LeagueId}", request.TeamName, league.Id);
        return Ok(new AuthResponse(team.Id, team.UserName ?? "", team.LeagueId, team.DraftPosition));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok();
    }
}
