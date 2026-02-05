# Fantasy Football Draft & Live Scoring

A real-time fantasy football application with snake draft functionality and live scoring updates via SignalR.

The idea behind this app was to build something I could play with my out-of-state family members while they were stuck inside due to the snowstorm last weekend (January 25, 2026). It also gave me a deadline to have something working and deployed, and some guardrails to constrain the open-ended problem of what to build.

## Features

- **User Authentication** - Simple team registration and login via ASP.NET Identity
- **Snake Draft** - 4-team leagues with randomized draft order and real-time pick notifications
- **Live Scoring** - Automatic score updates during NFL games via SportsRadar API
- **Real-time Updates** - SignalR hubs for instant draft picks and score changes

## Tech Stack

- .NET 8 / ASP.NET Core
- Angular 21 with Angular Material
- Entity Framework Core with SQL Server
- SignalR for real-time communication
- ASP.NET Core Identity for authentication
- SportsRadar API for live NFL statistics
- xUnit for testing

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) (for the Angular frontend)
- SQL Server (local or Azure SQL)
- SportsRadar API key (optional, for live scoring)

### Setup

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd feature23
   ```

2. Configure the database connection string in `appsettings.Development.json` or via user secrets:
   ```bash
   cd src/FantasyFootball.Web
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
   ```

3. (Optional) Configure SportsRadar API key:
   ```bash
   export SPORTRADAR_API_KEY="your-api-key"
   ```
   Or set it in `appsettings.json` under `LiveScoring:ApiKey`.

4. Install Angular dependencies:
   ```bash
   cd client
   npm install
   ```

5. Apply database migrations:
   ```bash
   dotnet ef database update --project src/FantasyFootball.Web
   ```

### Running the Application

Run both the backend and the Angular dev server:

```bash
# Terminal 1 - Backend API
dotnet run --project src/FantasyFootball.Web

# Terminal 2 - Angular dev server (proxies API requests to backend)
cd client && npm start
```

Production builds and deployment are handled by GitHub Actions on push to `main`.

## Testing

Run all tests:
```bash
dotnet test
```

Run tests with coverage:
```bash
dotnet test --collect:"XPlat Code Coverage"
```

Tests use an in-memory database and cover draft logic and scoring calculations.

## Deployment

### Azure App Service

1. Create an Azure SQL Database and note the connection string
2. Create an App Service (Linux, .NET 8)
3. Configure connection string in App Service Configuration
4. Enable Managed Identity and grant SQL access
5. Deploy via GitHub Actions, Azure CLI, or Visual Studio

```bash
# Example Azure CLI deployment
az webapp up --name your-app-name --resource-group your-rg --runtime "DOTNETCORE:8.0"
```

### Environment Variables

| Variable | Description |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `SPORTRADAR_API_KEY` | API key for live NFL statistics |

## Project Structure

```
client/                            # Angular 21 SPA
├── src/app/
│   ├── pages/                     # Page components (index, draft, scoreboard)
│   ├── components/                # Reusable UI components
│   ├── services/                  # API & SignalR services
│   └── guards/                    # Auth guard
└── proxy.conf.json                # Dev server proxy to backend

src/FantasyFootball.Web/
├── Configuration/                 # Options classes
├── Controllers/                   # API endpoints (Auth, Draft)
├── Data/                          # EF Core DbContext & migrations
├── Hubs/                          # SignalR hubs (Draft, Scoreboard)
├── Models/                        # Entity models and DTOs
├── Services/                      # Business logic services
└── wwwroot/                       # Angular build output (served in production)

tests/FantasyFootball.Tests/       # xUnit tests for draft and scoring logic
```

## Possible Enhancements

### Architecture Improvements

- **Extract service interfaces** - Register `IDraftService`, `IScoringService`, etc. for better testability and dependency injection
- **Consolidate DTOs** - Move scattered DTO classes from page models to a dedicated `Models/Dtos` folder
- **Add result types to StartDraftAsync** - Currently returns silently on failure; should return a result indicating success/failure
- Upgrade to .NET 10 before November 2026

### Code Quality

- **Reduce duplication in DraftService** - `MakePickAsync` and `MakeDefensePickAsync` share validation logic that could be extracted
- **Handle duplicate player names** - `StatsSyncService` uses player name as dictionary key; could fail if two players share a name
- **Strengthen password policy** - Current policy allows 4-character passwords with no complexity requirements.

### Features

- Support for weeks other than 2025/2026 Conference Championship Weekend.
- Support for leagues with different team counts (currently optimized for 4 teams)
- Sort team rosters by player position (instead of draft order)
- Optional filter for draft available players list that hides players if there are no open roster spots for their position.
