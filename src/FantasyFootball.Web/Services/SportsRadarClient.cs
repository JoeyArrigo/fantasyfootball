using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using FantasyFootball.Web.Configuration;

namespace FantasyFootball.Web.Services;

public class SportsRadarClient
{
    private readonly HttpClient _httpClient;
    private readonly LiveScoringOptions _options;
    private readonly ILogger<SportsRadarClient> _logger;

    public SportsRadarClient(HttpClient httpClient, IOptions<LiveScoringOptions> options, ILogger<SportsRadarClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<GameStatistics?> GetGameStatsAsync(string gameId)
    {
        var url = $"{_options.ApiBaseUrl}/games/{gameId}/statistics.json?api_key={_options.ApiKey}";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<GameStatistics>(url);
            return response;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to fetch game stats for {GameId}", gameId);
            return null;
        }
    }
}

// DTOs for SportsRadar API response
public class GameStatistics
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public GameSummary? Summary { get; set; }

    [JsonPropertyName("statistics")]
    public TeamStatistics? Statistics { get; set; }
}

public class GameSummary
{
    [JsonPropertyName("home")]
    public TeamSummary? Home { get; set; }

    [JsonPropertyName("away")]
    public TeamSummary? Away { get; set; }
}

public class TeamSummary
{
    [JsonPropertyName("alias")]
    public string Alias { get; set; } = string.Empty;

    [JsonPropertyName("points")]
    public int Points { get; set; }
}

public class TeamStatistics
{
    [JsonPropertyName("home")]
    public TeamStats? Home { get; set; }

    [JsonPropertyName("away")]
    public TeamStats? Away { get; set; }
}

public class TeamStats
{
    [JsonPropertyName("alias")]
    public string Alias { get; set; } = string.Empty;

    [JsonPropertyName("rushing")]
    public RushingStats? Rushing { get; set; }

    [JsonPropertyName("receiving")]
    public ReceivingStats? Receiving { get; set; }

    [JsonPropertyName("passing")]
    public PassingStats? Passing { get; set; }

    [JsonPropertyName("fumbles")]
    public FumbleStats? Fumbles { get; set; }

    [JsonPropertyName("field_goals")]
    public FieldGoalStats? FieldGoals { get; set; }

    [JsonPropertyName("extra_points")]
    public ExtraPointStats? ExtraPoints { get; set; }

    [JsonPropertyName("defense")]
    public DefenseStats? Defense { get; set; }

    [JsonPropertyName("int_returns")]
    public IntReturnStats? IntReturns { get; set; }
}

public class RushingStats
{
    [JsonPropertyName("players")]
    public List<RushingPlayer> Players { get; set; } = new();
}

public class RushingPlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("yards")]
    public int Yards { get; set; }

    [JsonPropertyName("touchdowns")]
    public int Touchdowns { get; set; }
}

public class ReceivingStats
{
    [JsonPropertyName("players")]
    public List<ReceivingPlayer> Players { get; set; } = new();
}

public class ReceivingPlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("receptions")]
    public int Receptions { get; set; }

    [JsonPropertyName("yards")]
    public int Yards { get; set; }

    [JsonPropertyName("touchdowns")]
    public int Touchdowns { get; set; }
}

public class PassingStats
{
    [JsonPropertyName("players")]
    public List<PassingPlayer> Players { get; set; } = new();
}

public class PassingPlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("yards")]
    public int Yards { get; set; }

    [JsonPropertyName("touchdowns")]
    public int Touchdowns { get; set; }

    [JsonPropertyName("interceptions")]
    public int Interceptions { get; set; }
}

public class FumbleStats
{
    [JsonPropertyName("players")]
    public List<FumblePlayer> Players { get; set; } = new();
}

public class FumblePlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("lost_fumbles")]
    public int LostFumbles { get; set; }
}

public class FieldGoalStats
{
    [JsonPropertyName("players")]
    public List<FieldGoalPlayer> Players { get; set; } = new();
}

public class FieldGoalPlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("made")]
    public int Made { get; set; }
}

public class ExtraPointStats
{
    [JsonPropertyName("kicks")]
    public ExtraPointKicks? Kicks { get; set; }
}

public class ExtraPointKicks
{
    [JsonPropertyName("players")]
    public List<ExtraPointPlayer> Players { get; set; } = new();
}

public class ExtraPointPlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("made")]
    public int Made { get; set; }
}

public class DefenseStats
{
    [JsonPropertyName("totals")]
    public DefenseTotals? Totals { get; set; }
}

public class DefenseTotals
{
    [JsonPropertyName("sacks")]
    public decimal Sacks { get; set; }

    [JsonPropertyName("interceptions")]
    public int Interceptions { get; set; }

    [JsonPropertyName("fumble_recoveries")]
    public int FumbleRecoveries { get; set; }
}

public class IntReturnStats
{
    [JsonPropertyName("totals")]
    public IntReturnTotals? Totals { get; set; }
}

public class IntReturnTotals
{
    [JsonPropertyName("touchdowns")]
    public int Touchdowns { get; set; }
}
