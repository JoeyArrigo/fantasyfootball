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
        // SportsRadarIds from divisional game data - 4 players unmatched (will use name fallback)
        var players = new List<NflPlayer>
        {
            // Top tier - sorted by PPR projected points descending
            new NflPlayer { Id = 1, Name = "Jaxon Smith-Njigba", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 20.8m, SportsRadarId = "6215db71-1e13-4c62-8f14-2005d33dee47" },
            new NflPlayer { Id = 2, Name = "Puka Nacua", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 20.8m, SportsRadarId = "111be44d-7bc2-4cad-934d-c9e946293b2f" },
            new NflPlayer { Id = 3, Name = "Kenneth Walker III", NflTeam = NflTeam.SEA, Position = Position.RB, ProjectedPoints = 19.9m, SportsRadarId = "22ee9bac-a64c-4d44-94fc-51d775465b3b" },
            new NflPlayer { Id = 4, Name = "Drake Maye", NflTeam = NflTeam.NE, Position = Position.QB, ProjectedPoints = 19.3m, SportsRadarId = "d0c0630e-8925-4b81-a32b-e4146d95f01f" },
            new NflPlayer { Id = 5, Name = "Matthew Stafford", NflTeam = NflTeam.LAR, Position = Position.QB, ProjectedPoints = 17.9m, SportsRadarId = "ade43b1a-0601-4672-83b6-d246bc066a19" },
            new NflPlayer { Id = 6, Name = "Sam Darnold", NflTeam = NflTeam.SEA, Position = Position.QB, ProjectedPoints = 16.1m, SportsRadarId = "13d826c5-9b22-4e0a-a877-02d8c84c546b" },
            new NflPlayer { Id = 7, Name = "RJ Harvey", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 14.9m, SportsRadarId = "fc6dbb83-b2b1-4962-b793-e79b2378b525" },
            new NflPlayer { Id = 8, Name = "Davante Adams", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 14.5m, SportsRadarId = "e7d6ae25-bf15-4660-8b37-c37716551de3" },
            new NflPlayer { Id = 9, Name = "Kyren Williams", NflTeam = NflTeam.LAR, Position = Position.RB, ProjectedPoints = 14.3m, SportsRadarId = "19d44771-8f1d-4127-9b7d-230da137f15d" },
            new NflPlayer { Id = 10, Name = "Rhamondre Stevenson", NflTeam = NflTeam.NE, Position = Position.RB, ProjectedPoints = 13.9m, SportsRadarId = "6260e78a-64e2-4f7e-9bf8-39948a17a370" },

            // Mid tier
            new NflPlayer { Id = 11, Name = "Jarrett Stidham", NflTeam = NflTeam.DEN, Position = Position.QB, ProjectedPoints = 13.7m }, // No SportsRadarId - will use name fallback
            new NflPlayer { Id = 12, Name = "Stefon Diggs", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 12.3m, SportsRadarId = "a1c40664-b265-4083-aad2-54b4c734f2c5" },
            new NflPlayer { Id = 13, Name = "Courtland Sutton", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 10.9m, SportsRadarId = "b55ae5ba-593f-4560-9cab-14e10698e01d" },
            new NflPlayer { Id = 14, Name = "Hunter Henry", NflTeam = NflTeam.NE, Position = Position.TE, ProjectedPoints = 10.4m, SportsRadarId = "705899da-3c20-4bc3-b5d0-2e6e40655131" },
            new NflPlayer { Id = 15, Name = "Kayshon Boutte", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 9.2m, SportsRadarId = "9c054866-5e6c-460b-9af3-ebf91e7d0a3e" },
            new NflPlayer { Id = 16, Name = "AJ Barner", NflTeam = NflTeam.SEA, Position = Position.TE, ProjectedPoints = 9.0m, SportsRadarId = "e96127b4-d381-43d4-b0ae-8790c706756f" },
            new NflPlayer { Id = 17, Name = "TreVeyon Henderson", NflTeam = NflTeam.NE, Position = Position.RB, ProjectedPoints = 8.9m, SportsRadarId = "0d9788e6-03ee-416d-8ba2-deb57037d209" },
            new NflPlayer { Id = 18, Name = "Pat Bryant", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 8.4m, SportsRadarId = "2858209e-4aa7-4539-9901-99a4d881229c" },
            new NflPlayer { Id = 19, Name = "Jason Myers", NflTeam = NflTeam.SEA, Position = Position.K, ProjectedPoints = 8.1m, SportsRadarId = "7af4c94b-529b-4403-ab66-2bfed3fcf0c7" },
            new NflPlayer { Id = 20, Name = "Cooper Kupp", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 8.1m, SportsRadarId = "2806e915-c46f-492f-8a29-71d3a85e5620" },

            // Lower tier
            new NflPlayer { Id = 21, Name = "Wil Lutz", NflTeam = NflTeam.DEN, Position = Position.K, ProjectedPoints = 7.5m, SportsRadarId = "c4cf84d0-6022-4ac1-a9ba-85587921c53f" },
            new NflPlayer { Id = 22, Name = "Harrison Mevis", NflTeam = NflTeam.LAR, Position = Position.K, ProjectedPoints = 7.0m, SportsRadarId = "663ada70-0717-11ef-94de-1b2fbd1e412b" },
            new NflPlayer { Id = 23, Name = "Andy Borregales", NflTeam = NflTeam.NE, Position = Position.K, ProjectedPoints = 6.9m, SportsRadarId = "80dce1ba-c997-47e6-a37e-e92fefcbdc1b" },
            new NflPlayer { Id = 24, Name = "Colby Parkinson", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 6.3m, SportsRadarId = "1ea7affb-e5e7-491a-aaa3-55e200b2eb48" },
            new NflPlayer { Id = 25, Name = "Rashid Shaheed", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 5.9m, SportsRadarId = "e1ecc660-cc9f-11ec-952e-a10f2c98fc4d" },
            new NflPlayer { Id = 26, Name = "Blake Corum", NflTeam = NflTeam.LAR, Position = Position.RB, ProjectedPoints = 5.5m, SportsRadarId = "93ba1da2-3679-4ddc-9687-0802349f9ee2" },
            new NflPlayer { Id = 27, Name = "Evan Engram", NflTeam = NflTeam.DEN, Position = Position.TE, ProjectedPoints = 5.5m, SportsRadarId = "e21365af-8d66-416e-b0a5-8816d18fcfd9" },
            new NflPlayer { Id = 28, Name = "Tyler Higbee", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 5.3m, SportsRadarId = "0df7912d-9e81-47ea-b4f7-d04986df4ee8" },
            new NflPlayer { Id = 29, Name = "Jaleel McLaughlin", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 4.6m, SportsRadarId = "60b4ded0-f321-11ed-ab27-e38fa04fd6c0" },
            new NflPlayer { Id = 30, Name = "Jordan Whittington", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 4.5m, SportsRadarId = "7cc58a3b-157a-4f43-a7de-5bc403f9ce6b" },

            // Deep picks
            new NflPlayer { Id = 31, Name = "Marvin Mims Jr.", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 4.5m, SportsRadarId = "fcd780e6-6d43-4c2e-b740-59ae09911345" },
            new NflPlayer { Id = 32, Name = "Lil'Jordan Humphrey", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 4.5m, SportsRadarId = "b7f930af-ddd2-4a48-9617-96bda81b0334" },
            new NflPlayer { Id = 33, Name = "DeMario Douglas", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 4.3m, SportsRadarId = "962496d4-9ffa-471b-8dd2-fc5e60fee84b" },
            new NflPlayer { Id = 34, Name = "Mack Hollins", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 4.2m }, // No SportsRadarId - will use name fallback
            new NflPlayer { Id = 35, Name = "Terrance Ferguson", NflTeam = NflTeam.LAR, Position = Position.TE, ProjectedPoints = 3.9m, SportsRadarId = "fdfc7b8e-a202-4459-91f8-be6e053e5d29" },
            new NflPlayer { Id = 36, Name = "Kyle Williams", NflTeam = NflTeam.NE, Position = Position.WR, ProjectedPoints = 3.3m, SportsRadarId = "3aa9330e-5201-4e99-ba55-0102f76bfe05" },
            new NflPlayer { Id = 37, Name = "Austin Hooper", NflTeam = NflTeam.NE, Position = Position.TE, ProjectedPoints = 3.0m, SportsRadarId = "90c2a93f-d837-4e1b-b57c-56648903a8db" },
            new NflPlayer { Id = 38, Name = "Konata Mumpfield", NflTeam = NflTeam.LAR, Position = Position.WR, ProjectedPoints = 2.3m, SportsRadarId = "ccb6d700-ac74-4f6b-9f86-d1aa74d0c318" },
            new NflPlayer { Id = 39, Name = "Troy Franklin", NflTeam = NflTeam.DEN, Position = Position.WR, ProjectedPoints = 2.3m }, // No SportsRadarId - will use name fallback
            new NflPlayer { Id = 40, Name = "Tyler Badie", NflTeam = NflTeam.DEN, Position = Position.RB, ProjectedPoints = 2.1m, SportsRadarId = "e62678b9-9816-420f-bf86-398e7fea7063" },
            new NflPlayer { Id = 41, Name = "Adam Trautman", NflTeam = NflTeam.DEN, Position = Position.TE, ProjectedPoints = 2.0m, SportsRadarId = "4e14183b-f974-4745-9d7f-8f5eb2a92a7d" },
            new NflPlayer { Id = 42, Name = "George Holani", NflTeam = NflTeam.SEA, Position = Position.RB, ProjectedPoints = 1.9m }, // No SportsRadarId - will use name fallback
            new NflPlayer { Id = 43, Name = "Jake Bobo", NflTeam = NflTeam.SEA, Position = Position.WR, ProjectedPoints = 1.5m, SportsRadarId = "7d80dd50-e9f5-11ed-9c34-3f26f2e7ed88" },
        };

        builder.Entity<NflPlayer>().HasData(players);
    }

    private static void SeedNflDefenses(ModelBuilder builder)
    {
        // TeamAlias matches SportsRadar's team alias in API responses
        builder.Entity<NflDefense>().HasData(
            new NflDefense { Id = 1, NflTeam = NflTeam.NE, ProjectedPoints = 7.6m, TeamAlias = "NE" },
            new NflDefense { Id = 2, NflTeam = NflTeam.DEN, ProjectedPoints = 7.0m, TeamAlias = "DEN" },
            new NflDefense { Id = 3, NflTeam = NflTeam.LAR, ProjectedPoints = 5.5m, TeamAlias = "LA" },  // SportsRadar uses "LA" not "LAR"
            new NflDefense { Id = 4, NflTeam = NflTeam.SEA, ProjectedPoints = 5.2m, TeamAlias = "SEA" }
        );
    }
}
