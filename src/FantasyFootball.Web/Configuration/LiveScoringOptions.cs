namespace FantasyFootball.Web.Configuration;

public class LiveScoringOptions
{
    public const string SectionName = "LiveScoring";

    public List<GameConfig> Games { get; set; } = new();
    public int PollingIntervalSeconds { get; set; } = 60;
    public int PreGameBufferMinutes { get; set; } = 5;
    public string ApiBaseUrl { get; set; } = "https://api.sportradar.com/nfl/official/trial/v7/en";
    public string ApiKey { get; set; } = string.Empty;
}

public class GameConfig
{
    public string GameId { get; set; } = string.Empty;
    public DateTime StartTimeUtc { get; set; }
}
