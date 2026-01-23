using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Web.Hubs;

[Authorize]
public class DraftHub : Hub
{
    private readonly AppDbContext _db;
    private readonly DraftService _draftService;

    public DraftHub(AppDbContext db, DraftService draftService)
    {
        _db = db;
        _draftService = draftService;
    }

    public async Task JoinDraftRoom(int leagueId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"league-{leagueId}");

        var league = await _db.Leagues
            .Include(l => l.Teams)
            .FirstOrDefaultAsync(l => l.Id == leagueId);

        if (league == null) return;

        // Notify everyone that a user joined
        await Clients.Group($"league-{leagueId}").SendAsync("TeamJoined", new
        {
            TeamCount = league.Teams.Count,
            Teams = league.Teams.Select(t => new { t.Id, t.UserName, t.DraftPosition })
        });

        // If 4 teams and draft not started, start it
        if (league.Teams.Count == 4 && !league.DraftStarted)
        {
            await _draftService.StartDraftAsync(leagueId);

            // Reload league to get updated draft order
            league = await _db.Leagues
                .Include(l => l.Teams)
                .FirstOrDefaultAsync(l => l.Id == leagueId);

            await Clients.Group($"league-{leagueId}").SendAsync("DraftStarted", new
            {
                DraftOrder = league!.DraftOrder,
                CurrentPick = league.CurrentPick,
                CurrentPickerTeamId = _draftService.GetCurrentPickerTeamId(league, league.CurrentPick),
                Teams = league.Teams.Select(t => new { t.Id, t.UserName, t.DraftPosition })
            });
        }
    }

    public async Task MakePick(int leagueId, int playerId, string slotPosition)
    {
        var teamId = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(teamId)) return;

        if (!Enum.TryParse<Position>(slotPosition, out var position))
        {
            await Clients.Caller.SendAsync("PickError", "Invalid position");
            return;
        }

        var result = await _draftService.MakePickAsync(leagueId, teamId, playerId, position);

        if (!result.Success)
        {
            await Clients.Caller.SendAsync("PickError", result.ErrorMessage);
            return;
        }

        var league = await _db.Leagues.FindAsync(leagueId);
        var player = result.Player;

        await Clients.Group($"league-{leagueId}").SendAsync("PlayerPicked", new
        {
            TeamId = teamId,
            Player = new { player!.Id, player.Name, player.Position, player.NflTeam },
            SlotPosition = slotPosition,
            PickNumber = result.RosterSlot!.PickNumber,
            NextPick = league!.CurrentPick,
            NextPickerTeamId = league.DraftComplete ? null : _draftService.GetCurrentPickerTeamId(league, league.CurrentPick),
            DraftComplete = league.DraftComplete
        });
    }

    public async Task MakeDefensePick(int leagueId, int defenseId)
    {
        var teamId = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(teamId)) return;

        var result = await _draftService.MakeDefensePickAsync(leagueId, teamId, defenseId);

        if (!result.Success)
        {
            await Clients.Caller.SendAsync("PickError", result.ErrorMessage);
            return;
        }

        var league = await _db.Leagues.FindAsync(leagueId);
        var defense = result.Defense;

        await Clients.Group($"league-{leagueId}").SendAsync("DefensePicked", new
        {
            TeamId = teamId,
            Defense = new { defense!.Id, defense.NflTeam },
            PickNumber = result.RosterSlot!.PickNumber,
            NextPick = league!.CurrentPick,
            NextPickerTeamId = league.DraftComplete ? null : _draftService.GetCurrentPickerTeamId(league, league.CurrentPick),
            DraftComplete = league.DraftComplete
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
