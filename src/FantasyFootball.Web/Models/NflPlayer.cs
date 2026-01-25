namespace FantasyFootball.Web.Models;

public class NflPlayer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public NflTeam NflTeam { get; set; }
    public Position Position { get; set; }

    // Passing stats
    public int PassYards { get; set; }
    public int PassTDs { get; set; }
    public int Interceptions { get; set; }

    // Rushing stats
    public int RushYards { get; set; }
    public int RushTDs { get; set; }

    // Receiving stats
    public int Receptions { get; set; }
    public int RecYards { get; set; }
    public int RecTDs { get; set; }

    // Turnovers
    public int FumblesLost { get; set; }

    // Kicker stats
    public int FieldGoalsMade { get; set; }
    public int ExtraPointsMade { get; set; }

    // Projected points (PPR scoring)
    public decimal ProjectedPoints { get; set; }

    // Live scoring
    public string? SportsRadarId { get; set; }
    public decimal FantasyPoints { get; set; }
}
