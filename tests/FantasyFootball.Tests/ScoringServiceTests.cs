using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Tests;

public class ScoringServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ScoringService _service;

    public ScoringServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _service = new ScoringService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    // QB Scoring Tests
    [Fact]
    public void CalculatePlayerScore_QB_PassingYards()
    {
        // Arrange - 0.04 points per passing yard
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Matthew Stafford",
            Position = Position.QB,
            NflTeam = NflTeam.LAR,
            PassYards = 300
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 300 * 0.04 = 12.0
        Assert.Equal(12.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_QB_PassingTouchdowns()
    {
        // Arrange - 4 points per passing TD
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Matthew Stafford",
            Position = Position.QB,
            NflTeam = NflTeam.LAR,
            PassTDs = 3
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 3 * 4 = 12.0
        Assert.Equal(12.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_QB_Interceptions()
    {
        // Arrange - -2 points per interception
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Matthew Stafford",
            Position = Position.QB,
            NflTeam = NflTeam.LAR,
            Interceptions = 2
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 2 * -2 = -4.0
        Assert.Equal(-4.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_QB_Combined()
    {
        // Arrange - Full QB stat line
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Matthew Stafford",
            Position = Position.QB,
            NflTeam = NflTeam.LAR,
            PassYards = 280,  // 11.2 pts
            PassTDs = 2,      // 8 pts
            Interceptions = 1 // -2 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 11.2 + 8 - 2 = 17.2
        Assert.Equal(17.2m, score);
    }

    // RB Scoring Tests
    [Fact]
    public void CalculatePlayerScore_RB_RushingYards()
    {
        // Arrange - 0.1 points per rushing yard
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Kyren Williams",
            Position = Position.RB,
            NflTeam = NflTeam.LAR,
            RushYards = 120
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 120 * 0.1 = 12.0
        Assert.Equal(12.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_RB_RushingTouchdowns()
    {
        // Arrange - 6 points per rushing TD
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Kyren Williams",
            Position = Position.RB,
            NflTeam = NflTeam.LAR,
            RushTDs = 2
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 2 * 6 = 12.0
        Assert.Equal(12.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_RB_Receiving_PPR()
    {
        // Arrange - 1 point per reception (PPR), 0.1 per receiving yard, 6 per TD
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Kyren Williams",
            Position = Position.RB,
            NflTeam = NflTeam.LAR,
            Receptions = 5,   // 5 pts (PPR)
            RecYards = 40,    // 4 pts
            RecTDs = 1        // 6 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 5 + 4 + 6 = 15.0
        Assert.Equal(15.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_RB_FumblesLost()
    {
        // Arrange - -2 points per fumble lost
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Kyren Williams",
            Position = Position.RB,
            NflTeam = NflTeam.LAR,
            RushYards = 100,  // 10 pts
            FumblesLost = 1   // -2 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 10 - 2 = 8.0
        Assert.Equal(8.0m, score);
    }

    // WR Scoring Tests
    [Fact]
    public void CalculatePlayerScore_WR_ReceivingStats()
    {
        // Arrange - PPR scoring
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Puka Nacua",
            Position = Position.WR,
            NflTeam = NflTeam.LAR,
            Receptions = 8,   // 8 pts (PPR)
            RecYards = 120,   // 12 pts
            RecTDs = 1        // 6 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 8 + 12 + 6 = 26.0
        Assert.Equal(26.0m, score);
    }

    // TE Scoring Tests
    [Fact]
    public void CalculatePlayerScore_TE_ReceivingStats()
    {
        // Arrange - Same as WR (PPR)
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Hunter Henry",
            Position = Position.TE,
            NflTeam = NflTeam.NE,
            Receptions = 6,   // 6 pts (PPR)
            RecYards = 75,    // 7.5 pts
            RecTDs = 1        // 6 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 6 + 7.5 + 6 = 19.5
        Assert.Equal(19.5m, score);
    }

    // Kicker Scoring Tests
    [Fact]
    public void CalculatePlayerScore_K_FieldGoals()
    {
        // Arrange - 3 points per field goal
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Joshua Karty",
            Position = Position.K,
            NflTeam = NflTeam.LAR,
            FieldGoalsMade = 3
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 3 * 3 = 9.0
        Assert.Equal(9.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_K_ExtraPoints()
    {
        // Arrange - 1 point per extra point
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Joshua Karty",
            Position = Position.K,
            NflTeam = NflTeam.LAR,
            ExtraPointsMade = 4
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 4 * 1 = 4.0
        Assert.Equal(4.0m, score);
    }

    [Fact]
    public void CalculatePlayerScore_K_Combined()
    {
        // Arrange - Full kicker stat line
        var player = new NflPlayer
        {
            Id = 1,
            Name = "Joshua Karty",
            Position = Position.K,
            NflTeam = NflTeam.LAR,
            FieldGoalsMade = 2,   // 6 pts
            ExtraPointsMade = 3   // 3 pts
        };

        // Act
        var score = _service.CalculatePlayerScore(player);

        // Assert - 6 + 3 = 9.0
        Assert.Equal(9.0m, score);
    }

    // DST Scoring Tests
    [Fact]
    public void CalculateDefenseScore_PointsAllowed_Shutout()
    {
        // Arrange - 10 points for shutout (0 points allowed)
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 0
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(10.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_PointsAllowed_1to6()
    {
        // Arrange - 7 points for 1-6 points allowed
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 6
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(7.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_PointsAllowed_7to13()
    {
        // Arrange - 4 points for 7-13 points allowed
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 10
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(4.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_PointsAllowed_14to20()
    {
        // Arrange - 1 point for 14-20 points allowed
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 17
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(1.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_PointsAllowed_21to27()
    {
        // Arrange - 0 points for 21-27 points allowed
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 24
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(0.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_PointsAllowed_28plus()
    {
        // Arrange - -4 points for 28+ points allowed
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 35
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(-4.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_Sacks()
    {
        // Arrange - 1 point per sack
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 21, // 0 pts from points allowed tier
            Sacks = 4           // 4 pts
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(4.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_Turnovers()
    {
        // Arrange - 2 points per turnover (INT + fumble recovery)
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 21,    // 0 pts
            Interceptions = 2,     // 4 pts
            FumblesRecovered = 1   // 2 pts
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert - 0 + 4 + 2 = 6.0
        Assert.Equal(6.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_DefensiveTDs()
    {
        // Arrange - 6 points per defensive TD
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 21,  // 0 pts
            DefensiveTDs = 1     // 6 pts
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(6.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_Safeties()
    {
        // Arrange - 2 points per safety
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 21,  // 0 pts
            Safeties = 1         // 2 pts
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert
        Assert.Equal(2.0m, score);
    }

    [Fact]
    public void CalculateDefenseScore_Combined()
    {
        // Arrange - Full defensive stat line
        var defense = new NflDefense
        {
            Id = 1,
            NflTeam = NflTeam.DEN,
            PointsAllowed = 10,    // 4 pts (7-13 tier)
            Sacks = 3,             // 3 pts
            Interceptions = 2,     // 4 pts
            FumblesRecovered = 1,  // 2 pts
            DefensiveTDs = 1,      // 6 pts
            Safeties = 0           // 0 pts
        };

        // Act
        var score = _service.CalculateDefenseScore(defense);

        // Assert - 4 + 3 + 4 + 2 + 6 + 0 = 19.0
        Assert.Equal(19.0m, score);
    }

    // Team Total Score Tests
    [Fact]
    public async Task CalculateTeamScore_SumsAllRosterSlots()
    {
        // Arrange
        var league = new League { Id = 1 };
        var team = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };

        var qb = new NflPlayer { Id = 1, Name = "Matthew Stafford", Position = Position.QB, NflTeam = NflTeam.LAR, PassYards = 250, PassTDs = 2 };
        var rb = new NflPlayer { Id = 2, Name = "Kyren Williams", Position = Position.RB, NflTeam = NflTeam.LAR, RushYards = 100, RushTDs = 1 };
        var defense = new NflDefense { Id = 1, NflTeam = NflTeam.DEN, PointsAllowed = 14, Sacks = 2 };

        _db.Leagues.Add(league);
        _db.Users.Add(team);
        _db.NflPlayers.AddRange(qb, rb);
        _db.NflDefenses.Add(defense);
        _db.RosterSlots.AddRange(
            new RosterSlot { TeamId = "team1", Position = Position.QB, NflPlayerId = 1, PickNumber = 1 },
            new RosterSlot { TeamId = "team1", Position = Position.RB, NflPlayerId = 2, PickNumber = 2 },
            new RosterSlot { TeamId = "team1", Position = Position.DST, NflDefenseId = 1, PickNumber = 3 }
        );
        await _db.SaveChangesAsync();

        // Act
        var score = await _service.CalculateTeamScoreAsync("team1");

        // Assert
        // QB: 250*0.04 + 2*4 = 10 + 8 = 18
        // RB: 100*0.1 + 1*6 = 10 + 6 = 16
        // DST: 1 (14-20 tier) + 2 (sacks) = 3
        // Total: 18 + 16 + 3 = 37
        Assert.Equal(37.0m, score);
    }
}
