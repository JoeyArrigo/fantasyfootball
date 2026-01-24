using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FantasyFootball.Web.Models;

namespace FantasyFootball.Web.Data;

public class AppDbContext : IdentityDbContext<Team>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<League> Leagues => Set<League>();
    public DbSet<NflPlayer> NflPlayers => Set<NflPlayer>();
    public DbSet<NflDefense> NflDefenses => Set<NflDefense>();
    public DbSet<RosterSlot> RosterSlots => Set<RosterSlot>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Team>()
            .HasOne(t => t.League)
            .WithMany(l => l.Teams)
            .HasForeignKey(t => t.LeagueId);

        builder.Entity<RosterSlot>()
            .HasOne(rs => rs.Team)
            .WithMany(t => t.RosterSlots)
            .HasForeignKey(rs => rs.TeamId);

        builder.Entity<RosterSlot>()
            .HasOne(rs => rs.NflPlayer)
            .WithMany()
            .HasForeignKey(rs => rs.NflPlayerId);

        builder.Entity<RosterSlot>()
            .HasOne(rs => rs.NflDefense)
            .WithMany()
            .HasForeignKey(rs => rs.NflDefenseId);

        // Seed NFL Players
        SeedNflPlayers(builder);
        SeedNflDefenses(builder);
    }

    private static void SeedNflPlayers(ModelBuilder builder)
    {
        // Players sorted by PPR projected points (default draft order)
        // PPR calculation: Standard projected points + projected receptions
        var players = new List<NflPlayer>
        {
            // Top tier - sorted by PPR projected points descending
            new NflPlayer { Id = 1, Name = "Jaxon Smith-Njigba", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 20.8m },
            new NflPlayer { Id = 2, Name = "Puka Nacua", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 20.8m },
            new NflPlayer { Id = 3, Name = "Kenneth Walker III", NflTeam = NflTeam.SEA, Position = Position.RB, ProjectedPoints = 19.9m },
            new NflPlayer { Id = 4, Name = "Drake Maye", NflTeam = NflTeam.NE, Position = Position.QB, ProjectedPoints = 19.3m },
            new NflPlayer { Id = 5, Name = "Matthew Stafford", NflTeam = NflTeam.LAR, Position = Position.QB, ProjectedPoints = 17.9m },
            new NflPlayer { Id = 6, Name = "Sam Darnold", NflTeam = NflTeam.SEA, Position = Position.QB, ProjectedPoints = 16.1m },
            new NflPlayer { Id = 7, Name = "RJ Harvey", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 14.9m },
            new NflPlayer { Id = 8, Name = "Davante Adams", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 14.5m },
            new NflPlayer { Id = 9, Name = "Kyren Williams", NflTeam = NflTeam.LAR, Position = Position.RB, ProjectedPoints = 14.3m },
            new NflPlayer { Id = 10, Name = "Rhamondre Stevenson", NflTeam = NflTeam.NE, Position = Position.RB, ProjectedPoints = 13.9m },

            // Mid tier
            new NflPlayer { Id = 11, Name = "Jarrett Stidham", NflTeam = NflTeam.DEN, Position = Position.QB, ProjectedPoints = 13.7m },
            new NflPlayer { Id = 12, Name = "Stefon Diggs", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 12.3m },
            new NflPlayer { Id = 13, Name = "Courtland Sutton", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 10.9m },
            new NflPlayer { Id = 14, Name = "Hunter Henry", NflTeam = NflTeam.NE, Position = Position.TE, ProjectedPoints = 10.4m },
            new NflPlayer { Id = 15, Name = "Kayshon Boutte", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 9.2m },
            new NflPlayer { Id = 16, Name = "AJ Barner", NflTeam = NflTeam.SEA, Position = Position.TE, ProjectedPoints = 9.0m },
            new NflPlayer { Id = 17, Name = "TreVeyon Henderson", NflTeam = NflTeam.NE, Position = Position.RB, ProjectedPoints = 8.9m },
            new NflPlayer { Id = 18, Name = "Pat Bryant", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 8.4m },
            new NflPlayer { Id = 19, Name = "Jason Myers", NflTeam = NflTeam.SEA, Position = Position.K, ProjectedPoints = 8.1m },
            new NflPlayer { Id = 20, Name = "Cooper Kupp", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 8.1m },

            // Lower tier
            new NflPlayer { Id = 21, Name = "Wil Lutz", NflTeam = NflTeam.DEN, Position = Position.K, ProjectedPoints = 7.5m },
            new NflPlayer { Id = 22, Name = "Harrison Mevis", NflTeam = NflTeam.LAR, Position = Position.K, ProjectedPoints = 7.0m },
            new NflPlayer { Id = 23, Name = "Andy Borregales", NflTeam = NflTeam.NE, Position = Position.K, ProjectedPoints = 6.9m },
            new NflPlayer { Id = 24, Name = "Colby Parkinson", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 6.3m },
            new NflPlayer { Id = 25, Name = "Rashid Shaheed", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 5.9m },
            new NflPlayer { Id = 26, Name = "Blake Corum", NflTeam = NflTeam.LAR, Position = Position.RB, ProjectedPoints = 5.5m },
            new NflPlayer { Id = 27, Name = "Evan Engram", NflTeam = NflTeam.DEN, Position = Position.TE, ProjectedPoints = 5.5m },
            new NflPlayer { Id = 28, Name = "Tyler Higbee", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 5.3m },
            new NflPlayer { Id = 29, Name = "Jaleel McLaughlin", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 4.6m },
            new NflPlayer { Id = 30, Name = "Jordan Whittington", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 4.5m },

            // Deep picks
            new NflPlayer { Id = 31, Name = "Marvin Mims Jr.", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 4.5m },
            new NflPlayer { Id = 32, Name = "Lil'Jordan Humphrey", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 4.5m },
            new NflPlayer { Id = 33, Name = "DeMario Douglas", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 4.3m },
            new NflPlayer { Id = 34, Name = "Mack Hollins", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 4.2m },
            new NflPlayer { Id = 35, Name = "Terrance Ferguson", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 3.9m },
            new NflPlayer { Id = 36, Name = "Kyle Williams", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 3.3m },
            new NflPlayer { Id = 37, Name = "Austin Hooper", NflTeam = NflTeam.NE, Position = Position.TE, ProjectedPoints = 3.0m },
            new NflPlayer { Id = 38, Name = "Konata Mumpfield", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 2.3m },
            new NflPlayer { Id = 39, Name = "Troy Franklin", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 2.3m },
            new NflPlayer { Id = 40, Name = "Tyler Badie", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 2.1m },
            new NflPlayer { Id = 41, Name = "Adam Trautman", NflTeam = NflTeam.DEN, Position = Position.TE, ProjectedPoints = 2.0m },
            new NflPlayer { Id = 42, Name = "George Holani", NflTeam = NflTeam.SEA, Position = Position.RB, ProjectedPoints = 1.9m },
            new NflPlayer { Id = 43, Name = "Jake Bobo", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 1.5m },
        };

        builder.Entity<NflPlayer>().HasData(players);
    }

    private static void SeedNflDefenses(ModelBuilder builder)
    {
        builder.Entity<NflDefense>().HasData(
            new NflDefense { Id = 1, NflTeam = NflTeam.NE, ProjectedPoints = 7.6m },
            new NflDefense { Id = 2, NflTeam = NflTeam.DEN, ProjectedPoints = 7.0m },
            new NflDefense { Id = 3, NflTeam = NflTeam.LAR, ProjectedPoints = 5.5m },
            new NflDefense { Id = 4, NflTeam = NflTeam.SEA, ProjectedPoints = 5.2m }
        );
    }
}
