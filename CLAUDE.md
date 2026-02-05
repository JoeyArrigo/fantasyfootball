# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What This Is

A real-time fantasy football draft and live scoring app for 4-team leagues playing NFL Conference Championship Weekend. Built for family use during a specific weekend (Jan 25, 2026).

## Commands

### Backend (.NET 8)
```bash
dotnet run --project src/FantasyFootball.Web          # Run backend (serves Angular from wwwroot/browser)
dotnet test                                            # Run all xUnit tests
dotnet test --filter "FullyQualifiedName~ScoringService"  # Run single test class
dotnet ef database update --project src/FantasyFootball.Web  # Apply migrations
```

### Frontend (Angular 21, from `client/` directory)
```bash
cd client && npm install                               # Install dependencies
cd client && npm run build                             # Production build → src/FantasyFootball.Web/wwwroot/
cd client && npm start                                 # Dev server with proxy to backend on :5227
```

### Development workflow
Run the .NET backend and Angular dev server simultaneously. The Angular dev server proxies `/api/*`, `/drafthub`, and `/scoreboardhub` to `http://localhost:5227` (configured in `client/proxy.conf.json`).

### CI/CD
GitHub Actions (`.github/workflows/main_familyfootball.yml`) builds Angular then publishes .NET to Azure App Service.

## Architecture

### Two-process stack
- **Backend**: ASP.NET Core 8 with EF Core (SQL Server), Identity for auth, SignalR for real-time
- **Frontend**: Angular 21 SPA (standalone components, signals, Angular Material). Output builds into the backend's `wwwroot/` so production is a single deployable

### Key data flow
1. **Registration** (`POST /api/auth/register`): Creates a Team (which extends IdentityUser), auto-assigns to a league with <4 teams or creates a new league
2. **Draft**: When 4th team connects to DraftHub, draft starts automatically with random snake order. Picks go through SignalR (`MakePick`/`MakeDefensePick`), not REST
3. **Live scoring**: `LiveScoringService` (hosted background service) polls SportsRadar API every 60s during games, `StatsSyncService` updates player stats in DB, then broadcasts via ScoreboardHub

### Domain model
- **League** → has 4 Teams, owns draft state (order stored as JSON string of team IDs, current pick number)
- **Team** (extends IdentityUser) → belongs to League, has RosterSlots
- **RosterSlot** → links Team to either NflPlayer or NflDefense, tracks position (QB/RB/WR/TE/FLEX/K/DST) and pick number
- **NflPlayer** / **NflDefense** → seeded data (43 players + 4 defenses), stats fields updated by live scoring

### Snake draft logic
7 rounds, 4 teams. Odd rounds go 1→4, even rounds go 4→1. Draft order is randomized once at start. `DraftService.GetCurrentPickerTeamId()` resolves pick number → team using modular arithmetic on the order array.

### SignalR hubs
- **DraftHub** (`/drafthub`, requires auth): `JoinDraftRoom`, `MakePick`, `MakeDefensePick`. Broadcasts `TeamJoined`, `DraftStarted`, `PlayerPicked`, `DefensePicked`, `PickError`
- **ScoreboardHub** (`/scoreboardhub`, public): `JoinScoreboard`, `RequestUpdate`. Broadcasts `ScoreUpdate`

### Angular frontend structure
- Pages: `IndexPage` (login/register), `DraftPage` (auth-guarded), `ScoreboardPage`
- Services: `AuthService`, `DraftService`, `ScoreboardService` (each manages SignalR connections and state via signals)
- Components: `PlayerListComponent`, `RosterComponent`, `DraftBoardComponent`, `PositionBadgeComponent`

### Scoring rules (PPR)
Pass: 0.04/yd, 4/TD, -2/INT. Rush: 0.1/yd, 6/TD. Receive: 1/rec, 0.1/yd, 6/TD. Fumble: -2. K: 3/FG, 1/XP. Defense: tiered points-allowed + 1/sack, 2/turnover, 6/def TD, 2/safety.

## Conventions
- Backend services are registered as concrete types (no interfaces)
- Angular uses standalone components (no NgModules), signals for state, and `skipTests: true` in schematics
- Prettier configured in `client/package.json`: 100 char width, single quotes, angular HTML parser
- Position enum: QB, RB, WR, TE, FLEX, K, DST. FLEX accepts RB/WR/TE during draft
