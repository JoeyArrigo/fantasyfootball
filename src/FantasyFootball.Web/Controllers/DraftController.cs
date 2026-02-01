using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Web.Controllers;

[ApiController]
[Route("api/draft")]
[Authorize]
public class DraftController : ControllerBase
{
    private readonly UserManager<Team> _userManager;
    private readonly AppDbContext _db;
    private readonly DraftService _draftService;

    public DraftController(
        UserManager<Team> userManager,
        AppDbContext db,
        DraftService draftService)
    {
        _userManager = userManager;
        _db = db;
        _draftService = draftService;
    }

    [HttpGet("state")]
    public async Task<IActionResult> GetDraftState()
    {
        var currentTeam = await _userManager.GetUserAsync(User);
        if (currentTeam == null)
        {
            return Unauthorized();
        }

        var league = await _db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == currentTeam.LeagueId);

        if (league == null)
        {
            return NotFound(new { error = "League not found" });
        }

        // Load available players and defenses
        var availablePlayers = await _draftService.GetAvailablePlayersAsync(league.Id);
        var availableDefenses = await _draftService.GetAvailableDefensesAsync(league.Id);

        // Load all picks made in this league for draft board hydration
        var allRosterSlots = await _db.RosterSlots
            .Include(rs => rs.NflPlayer)
            .Include(rs => rs.NflDefense)
            .Include(rs => rs.Team)
            .Where(rs => rs.Team.LeagueId == league.Id)
            .ToListAsync();

        var allPicks = allRosterSlots.Select(rs => new
        {
            rs.PickNumber,
            rs.TeamId,
            SlotPosition = rs.Position.ToString(),
            PlayerName = rs.NflPlayer?.Name,
            PlayerPosition = rs.NflPlayer?.Position.ToString(),
            DefenseTeam = rs.NflDefense?.NflTeam.ToString()
        }).ToList();

        // Load current team's roster
        var myRoster = allRosterSlots
            .Where(rs => rs.TeamId == currentTeam.Id)
            .Select(rs => new
            {
                Position = rs.Position.ToString(),
                PlayerName = rs.NflPlayer?.Name ?? (rs.NflDefense != null ? $"{rs.NflDefense.NflTeam} DEF" : null),
                PlayerPosition = rs.NflPlayer?.Position.ToString(),
                PickNumber = rs.PickNumber
            }).ToList();

        // Calculate current picker if draft is in progress
        string? currentPickerTeamId = null;
        if (league.DraftStarted && !league.DraftComplete)
        {
            currentPickerTeamId = _draftService.GetCurrentPickerTeamId(league, league.CurrentPick);
        }

        return Ok(new
        {
            CurrentTeam = new
            {
                currentTeam.Id,
                currentTeam.UserName,
                currentTeam.DraftPosition
            },
            League = new
            {
                league.Id,
                league.DraftStarted,
                league.DraftComplete,
                league.CurrentPick,
                league.DraftOrder,
                Teams = league.Teams.Select(t => new { t.Id, t.UserName, t.DraftPosition })
            },
            AvailablePlayers = availablePlayers.Select(p => new
            {
                p.Id,
                p.Name,
                Position = p.Position.ToString(),
                NflTeam = p.NflTeam.ToString(),
                p.ProjectedPoints
            }),
            AvailableDefenses = availableDefenses.Select(d => new
            {
                d.Id,
                NflTeam = d.NflTeam.ToString(),
                d.ProjectedPoints
            }),
            AllPicks = allPicks,
            MyRoster = myRoster,
            CurrentPickerTeamId = currentPickerTeamId
        });
    }
}
