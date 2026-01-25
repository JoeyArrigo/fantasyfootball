namespace FantasyFootball.Web.Models;

public class NflDefense
{
    public int Id { get; set; }
    public NflTeam NflTeam { get; set; }

    public int PointsAllowed { get; set; }
    public int Sacks { get; set; }
    public int Interceptions { get; set; }
    public int FumblesRecovered { get; set; }
    public int DefensiveTDs { get; set; }
    public int Safeties { get; set; }

    // Projected points
    public decimal ProjectedPoints { get; set; }

    // Live scoring
    public string TeamAlias { get; set; } = string.Empty;
    public decimal FantasyPoints { get; set; }
}
