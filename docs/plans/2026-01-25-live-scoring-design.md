# Live Scoring Design

Real-time fantasy score updates for Conference Championship games (2026-01-25).

## Overview

Poll SportsRadar API during games, update player stats and fantasy points, broadcast to connected clients via SignalR.

## Constraints

- SportsRadar trial: 1,000 requests, 1 query/second
- 2 games, ~7 hours total → 60-second polling = ~840 requests (within limit)
- Single writer (polling service) to avoid deadlocks

## Database Changes

### NflPlayer
- Add `SportsRadarId` (string, nullable) - for API matching
- Add `FantasyPoints` (decimal) - calculated score, updated by polling service

### NflDefense
- Add `TeamAlias` (string) - "NE", "DEN", "LA", "SEA" for API matching
- Add `FantasyPoints` (decimal) - calculated score, updated by polling service

### Seed Data
- 39 players have SportsRadarId mapped (see `generate_migration_data.js` output)
- 4 unmatched players: Jarrett Stidham, Mack Hollins, Troy Franklin, George Holani
  - Will be matched by name fallback when they appear in API response

## Configuration

```json
{
  "LiveScoring": {
    "Games": [
      { "GameId": "5848514c-3977-4aa3-9db0-94ed5d0ebb34", "StartTimeUtc": "2026-01-25T20:00:00Z" },
      { "GameId": "5706f2e3-1c81-4f06-b756-65a3a68b726b", "StartTimeUtc": "2026-01-25T23:30:00Z" }
    ],
    "PollingIntervalSeconds": 60,
    "PreGameBufferMinutes": 5,
    "ApiBaseUrl": "https://api.sportradar.com/nfl/official/trial/v7/en"
  }
}
```

## New Services

### SportsRadarClient
HTTP client for API calls.

```csharp
public class SportsRadarClient
{
    Task<GameStatistics> GetGameStatsAsync(string gameId);
}
```

### LiveScoringService : BackgroundService
Timer loop that:
1. Checks current time against game windows (StartTimeUtc ± buffer)
2. If within window, polls active games
3. Calls StatsSyncService to update database
4. Broadcasts via ScoreboardHub

Only polls during game windows to preserve API quota.

### StatsSyncService
Maps API response to database entities.

```csharp
public class StatsSyncService
{
    Task SyncGameStatsAsync(GameStatistics stats);
}
```

Logic:
1. Load all NflPlayers and NflDefenses
2. Build dictionary by SportsRadarId for O(1) lookup
3. For each player in API response:
   - Match by SportsRadarId, or fallback to name match
   - If name match succeeds, backfill SportsRadarId for next time
   - UPDATE stats fields + recalculate FantasyPoints
4. For defenses: match by TeamAlias, update stats + FantasyPoints
5. SaveChanges (single transaction)

Key principle: UPDATE only, no INSERT. Players not in API response keep their current stats.

## Stat Mapping

### NflPlayer
| SportsRadar API | NflPlayer Field |
|-----------------|-----------------|
| rushing.players[].yards | RushYards |
| rushing.players[].touchdowns | RushTDs |
| passing.players[].yards | PassYards |
| passing.players[].touchdowns | PassTDs |
| passing.players[].interceptions | Interceptions |
| receiving.players[].receptions | Receptions |
| receiving.players[].yards | RecYards |
| receiving.players[].touchdowns | RecTDs |
| fumbles.players[].lost_fumbles | FumblesLost |
| field_goals.players[].made | FieldGoalsMade |
| extra_points.kicks.players[].made | ExtraPointsMade |

### NflDefense
| SportsRadar API | NflDefense Field |
|-----------------|------------------|
| opponent summary.points | PointsAllowed |
| defense.totals.sacks | Sacks |
| defense.totals.interceptions | Interceptions |
| defense.totals.fumble_recoveries | FumblesRecovered |
| int_returns.totals.touchdowns + fumbles.totals.opp_rec_tds | DefensiveTDs |
| (scoring plays) | Safeties |

## SignalR Changes

### ScoreboardHub.SendScoreUpdate
Expand payload to include player-level FantasyPoints:

```json
{
  "teamId": 1,
  "teamName": "User1",
  "totalScore": 123.4,
  "roster": [
    { "slotId": 1, "position": "QB", "playerName": "Drake Maye", "score": 22.5 },
    { "slotId": 2, "position": "RB", "playerName": "Rhamondre Stevenson", "score": 14.2 }
  ]
}
```

### scoreboard.js
Update individual player score cells:

```javascript
standings.forEach(team => {
    team.roster.forEach(slot => {
        const cell = document.getElementById(`slot-score-${slot.slotId}`);
        if (cell) cell.textContent = slot.score.toFixed(1);
    });
});
```

### Scoreboard.cshtml
Add id to player score cells:

```html
<td id="slot-score-@slotScore.Slot.Id" class="text-end">@slotScore.Score.ToString("F1")</td>
```

## Admin Changes

Remove manual stats entry UI. Any data fixes should be done via Azure admin console to avoid write conflicts with the polling service.

## Data Flow

```
[Game Clock]
    | (every 60s during game window)
    v
[LiveScoringService]
    |
    v
[SportsRadarClient.GetGameStatsAsync(gameId)]
    |
    v
[StatsSyncService.SyncGameStatsAsync()]
    - Match players by SportsRadarId (or name fallback)
    - UPDATE stats + FantasyPoints
    - No INSERT
    |
    v
[ScoreboardHub.BroadcastScoreUpdate()]
    |
    v
[Connected clients receive ScoreUpdate with player scores]
```

## Implementation Order

1. Database migration (schema + seed SportsRadarIds)
2. Configuration classes
3. SportsRadarClient
4. StatsSyncService
5. LiveScoringService
6. ScoreboardHub changes
7. Frontend changes (JS + Razor)
8. Remove admin manual entry UI
