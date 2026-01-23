using Microsoft.AspNetCore.Identity;

namespace FantasyFootball.Web.Models;

public class Team : IdentityUser
{
    public int? LeagueId { get; set; }
    public League? League { get; set; }
    public int DraftPosition { get; set; } // 1-4

    public ICollection<RosterSlot> RosterSlots { get; set; } = new List<RosterSlot>();
}
