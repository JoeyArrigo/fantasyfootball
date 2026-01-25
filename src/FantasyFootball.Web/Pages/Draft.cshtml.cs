using System.Text.Json;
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

    // Draft state for hydration
    public List<DraftPickDto> AllPicks { get; set; } = [];
    public List<RosterSlotDto> MyRoster { get; set; } = [];
    public string CurrentPickerTeamId { get; set; } = "";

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

        // Load all picks made in this league for draft board hydration
        var allRosterSlots = await _db.RosterSlots
            .Include(rs => rs.NflPlayer)
            .Include(rs => rs.NflDefense)
            .Include(rs => rs.Team)
            .Where(rs => rs.Team.LeagueId == League.Id)
            .ToListAsync();

        AllPicks = allRosterSlots.Select(rs => new DraftPickDto
        {
            PickNumber = rs.PickNumber,
            TeamId = rs.TeamId,
            SlotPosition = rs.Position.ToString(),
            PlayerName = rs.NflPlayer?.Name,
            PlayerPosition = rs.NflPlayer?.Position.ToString(),
            DefenseTeam = rs.NflDefense?.NflTeam.ToString()
        }).ToList();

        // Load current team's roster
        MyRoster = allRosterSlots
            .Where(rs => rs.TeamId == CurrentTeam.Id)
            .Select(rs => new RosterSlotDto
            {
                Position = rs.Position.ToString(),
                PlayerName = rs.NflPlayer?.Name ?? (rs.NflDefense != null ? $"{rs.NflDefense.NflTeam} DEF" : null)
            }).ToList();

        // Calculate current picker if draft is in progress
        if (League.DraftStarted && !League.DraftComplete)
        {
            CurrentPickerTeamId = _draftService.GetCurrentPickerTeamId(League, League.CurrentPick);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return RedirectToPage("/Index");
    }
}

public class DraftPickDto
{
    public int PickNumber { get; set; }
    public string TeamId { get; set; } = "";
    public string SlotPosition { get; set; } = "";
    public string? PlayerName { get; set; }
    public string? PlayerPosition { get; set; }
    public string? DefenseTeam { get; set; }
}

public class RosterSlotDto
{
    public string Position { get; set; } = "";
    public string? PlayerName { get; set; }
}
