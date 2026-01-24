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
        // Players sorted by projected points (default draft order)
        var players = new List<NflPlayer>
        {
            // Top tier
            new NflPlayer { Id = 1, Name = "Kyren Williams", NflTeam = NflTeam.LAR, Position = Position.RB },
            new NflPlayer { Id = 2, Name = "Puka Nacua", NflTeam = NflTeam.LAR, Position = Position.WR },
            new NflPlayer { Id = 3, Name = "Matthew Stafford", NflTeam = NflTeam.LAR, Position = Position.QB },
            new NflPlayer { Id = 4, Name = "Jaxon Smith-Njigba", NflTeam = NflTeam.SEA, Position = Position.WR },
            new NflPlayer { Id = 5, Name = "Kenneth Walker III", NflTeam = NflTeam.SEA, Position = Position.RB },
            new NflPlayer { Id = 6, Name = "Drake Maye", NflTeam = NflTeam.NE, Position = Position.QB },
            new NflPlayer { Id = 7, Name = "Sam Darnold", NflTeam = NflTeam.SEA, Position = Position.QB },
            new NflPlayer { Id = 8, Name = "Rhamondre Stevenson", NflTeam = NflTeam.NE, Position = Position.RB },
            new NflPlayer { Id = 9, Name = "Courtland Sutton", NflTeam = NflTeam.DEN, Position = Position.WR },
            new NflPlayer { Id = 10, Name = "DK Metcalf", NflTeam = NflTeam.SEA, Position = Position.WR },

            // Mid tier
            new NflPlayer { Id = 11, Name = "Cooper Kupp", NflTeam = NflTeam.LAR, Position = Position.WR },
            new NflPlayer { Id = 12, Name = "Jarrett Stidham", NflTeam = NflTeam.DEN, Position = Position.QB },
            new NflPlayer { Id = 13, Name = "Hunter Henry", NflTeam = NflTeam.NE, Position = Position.TE },
            new NflPlayer { Id = 14, Name = "RJ Harvey", NflTeam = NflTeam.DEN, Position = Position.RB },
            new NflPlayer { Id = 15, Name = "Stefon Diggs", NflTeam = NflTeam.NE, Position = Position.WR },
            new NflPlayer { Id = 16, Name = "J.K. Dobbins", NflTeam = NflTeam.DEN, Position = Position.RB },
            new NflPlayer { Id = 17, Name = "Colby Parkinson", NflTeam = NflTeam.LAR, Position = Position.TE },
            new NflPlayer { Id = 18, Name = "Jason Myers", NflTeam = NflTeam.SEA, Position = Position.K },
            new NflPlayer { Id = 19, Name = "Evan Engram", NflTeam = NflTeam.DEN, Position = Position.TE },
            new NflPlayer { Id = 20, Name = "Joshua Karty", NflTeam = NflTeam.LAR, Position = Position.K },

            // Lower tier
            new NflPlayer { Id = 21, Name = "Kayshon Boutte", NflTeam = NflTeam.NE, Position = Position.WR },
            new NflPlayer { Id = 22, Name = "TreVeyon Henderson", NflTeam = NflTeam.NE, Position = Position.RB },
            new NflPlayer { Id = 23, Name = "Zach Charbonnet", NflTeam = NflTeam.SEA, Position = Position.RB },
            new NflPlayer { Id = 24, Name = "Demario Douglas", NflTeam = NflTeam.NE, Position = Position.WR },
            new NflPlayer { Id = 25, Name = "Tyler Lockett", NflTeam = NflTeam.SEA, Position = Position.WR },
            new NflPlayer { Id = 26, Name = "Blake Corum", NflTeam = NflTeam.LAR, Position = Position.RB },
            new NflPlayer { Id = 27, Name = "Marvin Mims Jr.", NflTeam = NflTeam.DEN, Position = Position.WR },
            new NflPlayer { Id = 28, Name = "Noah Fant", NflTeam = NflTeam.SEA, Position = Position.TE },
            new NflPlayer { Id = 29, Name = "AJ Barner", NflTeam = NflTeam.SEA, Position = Position.TE },
            new NflPlayer { Id = 30, Name = "Troy Franklin", NflTeam = NflTeam.DEN, Position = Position.WR },

            // Deep picks
            new NflPlayer { Id = 31, Name = "Chad Ryland", NflTeam = NflTeam.NE, Position = Position.K },
            new NflPlayer { Id = 32, Name = "Demarcus Robinson", NflTeam = NflTeam.LAR, Position = Position.WR },
            new NflPlayer { Id = 33, Name = "Wil Lutz", NflTeam = NflTeam.DEN, Position = Position.K },
            new NflPlayer { Id = 34, Name = "Ja'Lynn Polk", NflTeam = NflTeam.NE, Position = Position.WR },
            new NflPlayer { Id = 35, Name = "Jake Bobo", NflTeam = NflTeam.SEA, Position = Position.WR },
            new NflPlayer { Id = 36, Name = "Greg Dulcich", NflTeam = NflTeam.DEN, Position = Position.TE },
            new NflPlayer { Id = 37, Name = "Tutu Atwell", NflTeam = NflTeam.LAR, Position = Position.WR },
            new NflPlayer { Id = 38, Name = "Antonio Gibson", NflTeam = NflTeam.NE, Position = Position.RB },
            new NflPlayer { Id = 39, Name = "Davis Allen", NflTeam = NflTeam.LAR, Position = Position.TE },
            new NflPlayer { Id = 40, Name = "Javonte Williams", NflTeam = NflTeam.DEN, Position = Position.RB },
            new NflPlayer { Id = 41, Name = "Austin Hooper", NflTeam = NflTeam.NE, Position = Position.TE },
            new NflPlayer { Id = 42, Name = "Kenny McIntosh", NflTeam = NflTeam.SEA, Position = Position.RB },
        };

        builder.Entity<NflPlayer>().HasData(players);
    }

    private static void SeedNflDefenses(ModelBuilder builder)
    {
        builder.Entity<NflDefense>().HasData(
            new NflDefense { Id = 1, NflTeam = NflTeam.DEN },
            new NflDefense { Id = 2, NflTeam = NflTeam.SEA },
            new NflDefense { Id = 3, NflTeam = NflTeam.NE },
            new NflDefense { Id = 4, NflTeam = NflTeam.LAR }
        );
    }
}
