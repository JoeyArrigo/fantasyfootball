using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Data;
using FantasyFootball.Web.Models;
using FantasyFootball.Web.Services;

namespace FantasyFootball.Tests;

public class DraftServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly DraftService _service;

    public DraftServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _service = new DraftService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    [Fact]
    public async Task GetAvailablePlayers_ReturnsOnlyUndraftedPlayers()
    {
        // Arrange
        var league = new League { Id = 1 };
        var team = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var player1 = new NflPlayer { Id = 1, Name = "Patrick Mahomes", Position = Position.QB, NflTeam = NflTeam.KansasCityChiefs };
        var player2 = new NflPlayer { Id = 2, Name = "Josh Allen", Position = Position.QB, NflTeam = NflTeam.BuffaloBills };

        _db.Leagues.Add(league);
        _db.Users.Add(team);
        _db.NflPlayers.AddRange(player1, player2);

        // Draft player1
        _db.RosterSlots.Add(new RosterSlot
        {
            TeamId = "team1",
            Position = Position.QB,
            NflPlayerId = 1,
            PickNumber = 1
        });
        await _db.SaveChangesAsync();

        // Act
        var available = await _service.GetAvailablePlayersAsync(1);

        // Assert
        Assert.Single(available);
        Assert.Equal("Josh Allen", available.First().Name);
    }

    [Fact]
    public async Task MakePick_ValidatesPositionEligibility_QBSlotOnlyAcceptsQB()
    {
        // Arrange
        var league = new League { Id = 1, DraftStarted = true, CurrentPick = 1, DraftOrder = "[\"team1\"]" };
        var team = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var rbPlayer = new NflPlayer { Id = 1, Name = "Saquon Barkley", Position = Position.RB, NflTeam = NflTeam.PhiladelphiaEagles };

        _db.Leagues.Add(league);
        _db.Users.Add(team);
        _db.NflPlayers.Add(rbPlayer);
        await _db.SaveChangesAsync();

        // Act & Assert - trying to draft RB into QB slot should fail
        var result = await _service.MakePickAsync(1, "team1", 1, Position.QB);

        Assert.False(result.Success);
        Assert.Contains("position", result.ErrorMessage?.ToLower() ?? "");
    }

    [Fact]
    public async Task MakePick_FlexSlotAcceptsRbWrTe()
    {
        // Arrange
        var league = new League { Id = 1, DraftStarted = true, CurrentPick = 1, DraftOrder = "[\"team1\"]" };
        var team = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var rbPlayer = new NflPlayer { Id = 1, Name = "Saquon Barkley", Position = Position.RB, NflTeam = NflTeam.PhiladelphiaEagles };

        _db.Leagues.Add(league);
        _db.Users.Add(team);
        _db.NflPlayers.Add(rbPlayer);
        await _db.SaveChangesAsync();

        // Act - RB into FLEX slot should succeed
        var result = await _service.MakePickAsync(1, "team1", 1, Position.FLEX);

        Assert.True(result.Success);
    }

    [Fact]
    public async Task GetCurrentPicker_SnakeOrderAlternatesCorrectly()
    {
        // Arrange - 4 teams, snake draft order 1-2-3-4-4-3-2-1...
        var league = new League
        {
            Id = 1,
            DraftStarted = true,
            DraftOrder = "[\"team1\",\"team2\",\"team3\",\"team4\"]",
            CurrentPick = 1
        };
        _db.Leagues.Add(league);
        await _db.SaveChangesAsync();

        // Act & Assert - verify snake order
        // Round 1: 1,2,3,4 (picks 1-4)
        Assert.Equal("team1", _service.GetCurrentPickerTeamId(league, 1));
        Assert.Equal("team2", _service.GetCurrentPickerTeamId(league, 2));
        Assert.Equal("team3", _service.GetCurrentPickerTeamId(league, 3));
        Assert.Equal("team4", _service.GetCurrentPickerTeamId(league, 4));

        // Round 2: 4,3,2,1 (picks 5-8)
        Assert.Equal("team4", _service.GetCurrentPickerTeamId(league, 5));
        Assert.Equal("team3", _service.GetCurrentPickerTeamId(league, 6));
        Assert.Equal("team2", _service.GetCurrentPickerTeamId(league, 7));
        Assert.Equal("team1", _service.GetCurrentPickerTeamId(league, 8));

        // Round 3: 1,2,3,4 (picks 9-12)
        Assert.Equal("team1", _service.GetCurrentPickerTeamId(league, 9));
        Assert.Equal("team4", _service.GetCurrentPickerTeamId(league, 12));
    }

    [Fact]
    public async Task MakePick_FailsWhenNotYourTurn()
    {
        // Arrange
        var league = new League
        {
            Id = 1,
            DraftStarted = true,
            CurrentPick = 1,
            DraftOrder = "[\"team1\",\"team2\"]"
        };
        var team1 = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var team2 = new Team { Id = "team2", UserName = "Team2", LeagueId = 1, DraftPosition = 2 };
        var player = new NflPlayer { Id = 1, Name = "Patrick Mahomes", Position = Position.QB, NflTeam = NflTeam.KansasCityChiefs };

        _db.Leagues.Add(league);
        _db.Users.AddRange(team1, team2);
        _db.NflPlayers.Add(player);
        await _db.SaveChangesAsync();

        // Act - team2 tries to pick when it's team1's turn
        var result = await _service.MakePickAsync(1, "team2", 1, Position.QB);

        Assert.False(result.Success);
        Assert.Contains("turn", result.ErrorMessage?.ToLower() ?? "");
    }

    [Fact]
    public async Task MakePick_SuccessfulPickAdvancesCurrentPick()
    {
        // Arrange
        var league = new League
        {
            Id = 1,
            DraftStarted = true,
            CurrentPick = 1,
            DraftOrder = "[\"team1\",\"team2\"]"
        };
        var team = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var player = new NflPlayer { Id = 1, Name = "Patrick Mahomes", Position = Position.QB, NflTeam = NflTeam.KansasCityChiefs };

        _db.Leagues.Add(league);
        _db.Users.Add(team);
        _db.NflPlayers.Add(player);
        await _db.SaveChangesAsync();

        // Act
        var result = await _service.MakePickAsync(1, "team1", 1, Position.QB);

        // Assert
        Assert.True(result.Success);
        var updatedLeague = await _db.Leagues.FindAsync(1);
        Assert.Equal(2, updatedLeague!.CurrentPick);
    }

    [Fact]
    public async Task MakePick_CannotDraftAlreadyDraftedPlayer()
    {
        // Arrange
        var league = new League
        {
            Id = 1,
            DraftStarted = true,
            CurrentPick = 2,
            DraftOrder = "[\"team1\",\"team2\"]"
        };
        var team1 = new Team { Id = "team1", UserName = "Team1", LeagueId = 1, DraftPosition = 1 };
        var team2 = new Team { Id = "team2", UserName = "Team2", LeagueId = 1, DraftPosition = 2 };
        var player = new NflPlayer { Id = 1, Name = "Patrick Mahomes", Position = Position.QB, NflTeam = NflTeam.KansasCityChiefs };

        _db.Leagues.Add(league);
        _db.Users.AddRange(team1, team2);
        _db.NflPlayers.Add(player);
        // Player already drafted by team1
        _db.RosterSlots.Add(new RosterSlot { TeamId = "team1", NflPlayerId = 1, Position = Position.QB, PickNumber = 1 });
        await _db.SaveChangesAsync();

        // Act - team2 tries to draft same player
        var result = await _service.MakePickAsync(1, "team2", 1, Position.QB);

        Assert.False(result.Success);
        Assert.Contains("drafted", result.ErrorMessage?.ToLower() ?? "");
    }
}
