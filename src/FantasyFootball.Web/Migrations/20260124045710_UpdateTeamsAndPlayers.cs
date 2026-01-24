using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FantasyFootball.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeamsAndPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NflTeam",
                value: 3);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NflTeam",
                value: 0);

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Kyren Williams", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Puka Nacua", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Matthew Stafford", 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jaxon Smith-Njigba", 1, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Kenneth Walker III", 1, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Drake Maye", 2, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Sam Darnold", 1, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Rhamondre Stevenson", 2, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Courtland Sutton", 3, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "DK Metcalf", 1, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Cooper Kupp");

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jarrett Stidham", 3, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Hunter Henry", 2, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "RJ Harvey", 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Stefon Diggs", 2, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "J.K. Dobbins", 3, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Colby Parkinson", 0, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Jason Myers", 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Evan Engram", 3, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Joshua Karty", 0, 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Kayshon Boutte", 2, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "TreVeyon Henderson", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Zach Charbonnet", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Demario Douglas", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Tyler Lockett", 1, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Blake Corum", 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Marvin Mims Jr.", 3, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Noah Fant", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "AJ Barner", 1, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Troy Franklin", 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Chad Ryland", 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Demarcus Robinson", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Wil Lutz", 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Ja'Lynn Polk", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Jake Bobo", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Greg Dulcich", 3, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Tutu Atwell", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Antonio Gibson", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Davis Allen", 0, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Javonte Williams", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Austin Hooper", 2, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Kenny McIntosh", 1, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NflTeam",
                value: 0);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NflTeam",
                value: 3);

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Patrick Mahomes", 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Isiah Pacheco", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Kareem Hunt", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Travis Kelce", 0, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Xavier Worthy", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "DeAndre Hopkins", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "JuJu Smith-Schuster", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Noah Gray", 0, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Harrison Butker", 0, 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Samaje Perine", 0, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 11,
                column: "Name",
                value: "Mecole Hardman");

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Justin Watson", 0, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Josh Allen", 1, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "James Cook", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Ray Davis", 1, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Dalton Kincaid", 1, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Khalil Shakir", 1, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Keon Coleman", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Curtis Samuel", 1, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Dawson Knox", 1, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Tyler Bass", 1, 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Ty Johnson", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Mack Hollins", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Amari Cooper", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jalen Hurts", 2, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Saquon Barkley", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Kenneth Gainwell", 2, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Dallas Goedert", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "A.J. Brown", 2, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "DeVonta Smith", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Jahan Dotson", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Grant Calcaterra", 2, 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Jake Elliott", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Will Shipley", 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Britain Covey", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Johnny Wilson", 2, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jayden Daniels", 3, 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Brian Robinson Jr.", 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Austin Ekeler", 3, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Zach Ertz", 3 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Terry McLaurin", 3, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Dyami Brown", 3, 2 });

            migrationBuilder.InsertData(
                table: "NflPlayers",
                columns: new[] { "Id", "ExtraPointsMade", "FieldGoalsMade", "FumblesLost", "Interceptions", "Name", "NflTeam", "PassTDs", "PassYards", "Position", "RecTDs", "RecYards", "Receptions", "RushTDs", "RushYards" },
                values: new object[,]
                {
                    { 43, 0, 0, 0, 0, "Olamide Zaccheaus", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 44, 0, 0, 0, 0, "John Bates", 3, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 45, 0, 0, 0, 0, "Zane Gonzalez", 3, 0, 0, 4, 0, 0, 0, 0, 0 },
                    { 46, 0, 0, 0, 0, "Jeremy McNichols", 3, 0, 0, 1, 0, 0, 0, 0, 0 },
                    { 47, 0, 0, 0, 0, "Noah Brown", 3, 0, 0, 2, 0, 0, 0, 0, 0 },
                    { 48, 0, 0, 0, 0, "Luke McCaffrey", 3, 0, 0, 2, 0, 0, 0, 0, 0 }
                });
        }
    }
}
