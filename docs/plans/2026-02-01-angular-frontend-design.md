# Angular Frontend Design

## Overview

Replace the ASP.NET Razor Pages frontend with an Angular SPA while keeping the existing backend (SignalR hubs, services, database).

## Architecture

```
/feature23
├── /client                    # Angular SPA
│   ├── src/
│   │   ├── app/
│   │   │   ├── pages/         # Route components
│   │   │   ├── components/    # Shared UI components
│   │   │   ├── services/      # API + SignalR services
│   │   │   └── guards/        # Auth guard
│   │   └── environments/
│   └── angular.json
│
├── /Controllers               # New API controllers
│   ├── AuthController.cs      # /api/auth/login, /register, /logout, /me
│   └── DraftController.cs     # /api/draft/state (initial hydration)
│
├── /Hubs                      # Existing SignalR hubs (unchanged)
└── /wwwroot                   # Angular build output
```

## Routes

| Route | Component | Auth |
|-------|-----------|------|
| `/` | IndexPage | Redirect to `/draft` if logged in |
| `/draft` | DraftPage | AuthGuard required |
| `/scoreboard` | ScoreboardPage | Public, `?leagueId=N` |

## Components

**Pages:**
- IndexPage - Login/Register tabs
- DraftPage - Main draft room
- ScoreboardPage - Final standings

**Shared:**
- PlayerListComponent - Available players with position filter
- RosterComponent - Team roster (7 slots)
- DraftBoardComponent - 7x4 pick grid
- StandingsTableComponent - Rankings with scores
- PositionBadgeComponent - Colored position pill

## Services

**AuthService:**
- login/register/logout via REST API
- checkAuth() for session validation
- Signals: isAuthenticated, currentTeam

**DraftService:**
- SignalR connection to /drafthub
- makePick/makeDefensePick methods
- Signals: leagueState, availablePlayers, allPicks, myRoster, currentPickerTeamId

**ScoreboardService:**
- SignalR connection to /scoreboardhub
- Signals: standings

## Implementation Steps

1. Scaffold Angular app in `/client`
2. Add basic routing (3 empty pages)
3. Add AuthService + API endpoints
4. Add AuthGuard + redirect logic
5. Build Index page (login/register UI)
6. Add DraftService (SignalR connection)
7. Build Draft page - waiting state
8. Build Draft page - player list
9. Build Draft page - roster display
10. Build Draft page - draft board
11. Build Draft page - pick functionality
12. Add ScoreboardService
13. Build Scoreboard page
14. Configure build output to `/wwwroot`
15. Cleanup - remove Razor pages

## Tech Decisions

- Cookie-based auth (keep existing ASP.NET Identity)
- Signals for state management
- Standalone components (Angular 20+ default)
- OnPush change detection
- Native control flow (@if, @for)
