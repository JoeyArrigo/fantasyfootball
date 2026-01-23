using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FantasyFootball.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Leagues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DraftOrder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DraftStarted = table.Column<bool>(type: "bit", nullable: false),
                    DraftComplete = table.Column<bool>(type: "bit", nullable: false),
                    CurrentPick = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leagues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NflDefenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NflTeam = table.Column<int>(type: "int", nullable: false),
                    PointsAllowed = table.Column<int>(type: "int", nullable: false),
                    Sacks = table.Column<int>(type: "int", nullable: false),
                    Interceptions = table.Column<int>(type: "int", nullable: false),
                    FumblesRecovered = table.Column<int>(type: "int", nullable: false),
                    DefensiveTDs = table.Column<int>(type: "int", nullable: false),
                    Safeties = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NflDefenses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NflPlayers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NflTeam = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    PassYards = table.Column<int>(type: "int", nullable: false),
                    PassTDs = table.Column<int>(type: "int", nullable: false),
                    Interceptions = table.Column<int>(type: "int", nullable: false),
                    RushYards = table.Column<int>(type: "int", nullable: false),
                    RushTDs = table.Column<int>(type: "int", nullable: false),
                    Receptions = table.Column<int>(type: "int", nullable: false),
                    RecYards = table.Column<int>(type: "int", nullable: false),
                    RecTDs = table.Column<int>(type: "int", nullable: false),
                    FumblesLost = table.Column<int>(type: "int", nullable: false),
                    FieldGoalsMade = table.Column<int>(type: "int", nullable: false),
                    ExtraPointsMade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NflPlayers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LeagueId = table.Column<int>(type: "int", nullable: true),
                    DraftPosition = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RosterSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    NflPlayerId = table.Column<int>(type: "int", nullable: true),
                    NflDefenseId = table.Column<int>(type: "int", nullable: true),
                    PickNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RosterSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RosterSlots_AspNetUsers_TeamId",
                        column: x => x.TeamId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RosterSlots_NflDefenses_NflDefenseId",
                        column: x => x.NflDefenseId,
                        principalTable: "NflDefenses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RosterSlots_NflPlayers_NflPlayerId",
                        column: x => x.NflPlayerId,
                        principalTable: "NflPlayers",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "NflDefenses",
                columns: new[] { "Id", "DefensiveTDs", "FumblesRecovered", "Interceptions", "NflTeam", "PointsAllowed", "Sacks", "Safeties" },
                values: new object[,]
                {
                    { 1, 0, 0, 0, 0, 0, 0, 0 },
                    { 2, 0, 0, 0, 1, 0, 0, 0 },
                    { 3, 0, 0, 0, 2, 0, 0, 0 },
                    { 4, 0, 0, 0, 3, 0, 0, 0 }
                });

            migrationBuilder.InsertData(
                table: "NflPlayers",
                columns: new[] { "Id", "ExtraPointsMade", "FieldGoalsMade", "FumblesLost", "Interceptions", "Name", "NflTeam", "PassTDs", "PassYards", "Position", "RecTDs", "RecYards", "Receptions", "RushTDs", "RushYards" },
                values: new object[,]
                {
                    { 1, 0, 0, 0, 0, "Patrick Mahomes", 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 2, 0, 0, 0, 0, "Isiah Pacheco", 0, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 3, 0, 0, 0, 0, "Kareem Hunt", 0, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 4, 0, 0, 0, 0, "Travis Kelce", 0, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 5, 0, 0, 0, 0, "Xavier Worthy", 0, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 6, 0, 0, 0, 0, "DeAndre Hopkins", 0, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 7, 0, 0, 0, 0, "JuJu Smith-Schuster", 0, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 8, 0, 0, 0, 0, "Noah Gray", 0, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 9, 0, 0, 0, 0, "Harrison Butker", 0, 0, 0, 4, 0, 0, 0, 0, 0 },
                    { 10, 0, 0, 0, 0, "Samaje Perine", 0, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 11, 0, 0, 0, 0, "Mecole Hardman", 0, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 12, 0, 0, 0, 0, "Justin Watson", 0, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 13, 0, 0, 0, 0, "Josh Allen", 1, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 14, 0, 0, 0, 0, "James Cook", 1, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 15, 0, 0, 0, 0, "Ray Davis", 1, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 16, 0, 0, 0, 0, "Dalton Kincaid", 1, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 17, 0, 0, 0, 0, "Khalil Shakir", 1, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 18, 0, 0, 0, 0, "Keon Coleman", 1, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 19, 0, 0, 0, 0, "Curtis Samuel", 1, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 20, 0, 0, 0, 0, "Dawson Knox", 1, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 21, 0, 0, 0, 0, "Tyler Bass", 1, 0, 0, 4, 0, 0, 0, 0, 0 },
                    { 22, 0, 0, 0, 0, "Ty Johnson", 1, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 23, 0, 0, 0, 0, "Mack Hollins", 1, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 24, 0, 0, 0, 0, "Amari Cooper", 1, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 25, 0, 0, 0, 0, "Jalen Hurts", 2, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 26, 0, 0, 0, 0, "Saquon Barkley", 2, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 27, 0, 0, 0, 0, "Kenneth Gainwell", 2, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 28, 0, 0, 0, 0, "Dallas Goedert", 2, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 29, 0, 0, 0, 0, "A.J. Brown", 2, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 30, 0, 0, 0, 0, "DeVonta Smith", 2, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 31, 0, 0, 0, 0, "Jahan Dotson", 2, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 32, 0, 0, 0, 0, "Grant Calcaterra", 2, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 33, 0, 0, 0, 0, "Jake Elliott", 2, 0, 0, 4, 0, 0, 0, 0, 0 },
                    { 34, 0, 0, 0, 0, "Will Shipley", 2, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 35, 0, 0, 0, 0, "Britain Covey", 2, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 36, 0, 0, 0, 0, "Johnny Wilson", 2, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 37, 0, 0, 0, 0, "Jayden Daniels", 3, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 38, 0, 0, 0, 0, "Brian Robinson Jr.", 3, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 39, 0, 0, 0, 0, "Austin Ekeler", 3, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 40, 0, 0, 0, 0, "Zach Ertz", 3, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 41, 0, 0, 0, 0, "Terry McLaurin", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 42, 0, 0, 0, 0, "Dyami Brown", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 43, 0, 0, 0, 0, "Olamide Zaccheaus", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 44, 0, 0, 0, 0, "John Bates", 3, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 45, 0, 0, 0, 0, "Zane Gonzalez", 3, 0, 0, 4, 0, 0, 0, 0, 0 },
                    { 46, 0, 0, 0, 0, "Jeremy McNichols", 3, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 47, 0, 0, 0, 0, "Noah Brown", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 48, 0, 0, 0, 0, "Luke McCaffrey", 3, 0, 0, 2, 0, 0, 0, 0, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LeagueId",
                table: "AspNetUsers",
                column: "LeagueId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RosterSlots_NflDefenseId",
                table: "RosterSlots",
                column: "NflDefenseId");

            migrationBuilder.CreateIndex(
                name: "IX_RosterSlots_NflPlayerId",
                table: "RosterSlots",
                column: "NflPlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_RosterSlots_TeamId",
                table: "RosterSlots",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "RosterSlots");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "NflDefenses");

            migrationBuilder.DropTable(
                name: "NflPlayers");

            migrationBuilder.DropTable(
                name: "Leagues");
        }
    }
}
