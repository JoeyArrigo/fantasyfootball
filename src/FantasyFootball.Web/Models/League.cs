namespace FantasyFootball.Web.Models;

public class League
{
    public int Id { get; set; }
    public string DraftOrder { get; set; } = "[]"; // JSON array of team IDs
    public bool DraftStarted { get; set; }
    public bool DraftComplete { get; set; }
    public int CurrentPick { get; set; }

    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
