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
        var players = new List<NflPlayer>();
        int id = 1;

        // Kansas City Chiefs
        players.AddRange(new[]
        {
            new NflPlayer { Id = id++, Name = "Patrick Mahomes", NflTeam = NflTeam.KansasCityChiefs, Position = Position.QB },
            new NflPlayer { Id = id++, Name = "Isiah Pacheco", NflTeam = NflTeam.KansasCityChiefs, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Kareem Hunt", NflTeam = NflTeam.KansasCityChiefs, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Travis Kelce", NflTeam = NflTeam.KansasCityChiefs, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Xavier Worthy", NflTeam = NflTeam.KansasCityChiefs, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "DeAndre Hopkins", NflTeam = NflTeam.KansasCityChiefs, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "JuJu Smith-Schuster", NflTeam = NflTeam.KansasCityChiefs, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Noah Gray", NflTeam = NflTeam.KansasCityChiefs, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Harrison Butker", NflTeam = NflTeam.KansasCityChiefs, Position = Position.K },
            new NflPlayer { Id = id++, Name = "Samaje Perine", NflTeam = NflTeam.KansasCityChiefs, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Mecole Hardman", NflTeam = NflTeam.KansasCityChiefs, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Justin Watson", NflTeam = NflTeam.KansasCityChiefs, Position = Position.WR },
        });

        // Buffalo Bills
        players.AddRange(new[]
        {
            new NflPlayer { Id = id++, Name = "Josh Allen", NflTeam = NflTeam.BuffaloBills, Position = Position.QB },
            new NflPlayer { Id = id++, Name = "James Cook", NflTeam = NflTeam.BuffaloBills, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Ray Davis", NflTeam = NflTeam.BuffaloBills, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Dalton Kincaid", NflTeam = NflTeam.BuffaloBills, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Khalil Shakir", NflTeam = NflTeam.BuffaloBills, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Keon Coleman", NflTeam = NflTeam.BuffaloBills, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Curtis Samuel", NflTeam = NflTeam.BuffaloBills, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Dawson Knox", NflTeam = NflTeam.BuffaloBills, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Tyler Bass", NflTeam = NflTeam.BuffaloBills, Position = Position.K },
            new NflPlayer { Id = id++, Name = "Ty Johnson", NflTeam = NflTeam.BuffaloBills, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Mack Hollins", NflTeam = NflTeam.BuffaloBills, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Amari Cooper", NflTeam = NflTeam.BuffaloBills, Position = Position.WR },
        });

        // Philadelphia Eagles
        players.AddRange(new[]
        {
            new NflPlayer { Id = id++, Name = "Jalen Hurts", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.QB },
            new NflPlayer { Id = id++, Name = "Saquon Barkley", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Kenneth Gainwell", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Dallas Goedert", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "A.J. Brown", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "DeVonta Smith", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Jahan Dotson", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Grant Calcaterra", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Jake Elliott", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.K },
            new NflPlayer { Id = id++, Name = "Will Shipley", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Britain Covey", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Johnny Wilson", NflTeam = NflTeam.PhiladelphiaEagles, Position = Position.WR },
        });

        // Washington Commanders
        players.AddRange(new[]
        {
            new NflPlayer { Id = id++, Name = "Jayden Daniels", NflTeam = NflTeam.WashingtonCommanders, Position = Position.QB },
            new NflPlayer { Id = id++, Name = "Brian Robinson Jr.", NflTeam = NflTeam.WashingtonCommanders, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Austin Ekeler", NflTeam = NflTeam.WashingtonCommanders, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Zach Ertz", NflTeam = NflTeam.WashingtonCommanders, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Terry McLaurin", NflTeam = NflTeam.WashingtonCommanders, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Dyami Brown", NflTeam = NflTeam.WashingtonCommanders, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Olamide Zaccheaus", NflTeam = NflTeam.WashingtonCommanders, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "John Bates", NflTeam = NflTeam.WashingtonCommanders, Position = Position.TE },
            new NflPlayer { Id = id++, Name = "Zane Gonzalez", NflTeam = NflTeam.WashingtonCommanders, Position = Position.K },
            new NflPlayer { Id = id++, Name = "Jeremy McNichols", NflTeam = NflTeam.WashingtonCommanders, Position = Position.RB },
            new NflPlayer { Id = id++, Name = "Noah Brown", NflTeam = NflTeam.WashingtonCommanders, Position = Position.WR },
            new NflPlayer { Id = id++, Name = "Luke McCaffrey", NflTeam = NflTeam.WashingtonCommanders, Position = Position.WR },
        });

        builder.Entity<NflPlayer>().HasData(players);
    }

    private static void SeedNflDefenses(ModelBuilder builder)
    {
        builder.Entity<NflDefense>().HasData(
            new NflDefense { Id = 1, NflTeam = NflTeam.KansasCityChiefs },
            new NflDefense { Id = 2, NflTeam = NflTeam.BuffaloBills },
            new NflDefense { Id = 3, NflTeam = NflTeam.PhiladelphiaEagles },
            new NflDefense { Id = 4, NflTeam = NflTeam.WashingtonCommanders }
        );
    }
}
