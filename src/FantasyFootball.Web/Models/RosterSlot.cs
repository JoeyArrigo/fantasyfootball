namespace FantasyFootball.Web.Models;

public class RosterSlot
{
    public int Id { get; set; }
    public string TeamId { get; set; } = string.Empty;
    public Team Team { get; set; } = null!;
    public Position Position { get; set; } // QB, RB, WR, TE, FLEX, K, DST

    public int? NflPlayerId { get; set; }
    public NflPlayer? NflPlayer { get; set; }

    public int? NflDefenseId { get; set; }
    public NflDefense? NflDefense { get; set; }

    public int PickNumber { get; set; }
}
