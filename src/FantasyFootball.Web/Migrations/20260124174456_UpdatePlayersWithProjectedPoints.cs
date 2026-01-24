using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyFootball.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePlayersWithProjectedPoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ProjectedPoints",
                table: "NflPlayers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ProjectedPoints",
                table: "NflDefenses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NflTeam", "ProjectedPoints" },
                values: new object[] { 2, 7.6m });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NflTeam", "ProjectedPoints" },
                values: new object[] { 3, 7.0m });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NflTeam", "ProjectedPoints" },
                values: new object[] { 0, 5.5m });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NflTeam", "ProjectedPoints" },
                values: new object[] { 1, 5.2m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Jaxon Smith-Njigba", 1, 2, 20.8m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProjectedPoints",
                value: 20.8m);

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Kenneth Walker III", 1, 1, 19.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Drake Maye", 2, 0, 19.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Matthew Stafford", 0, 0, 17.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Name", "NflTeam", "ProjectedPoints" },
                values: new object[] { "Sam Darnold", 1, 16.1m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "RJ Harvey", 3, 1, 14.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Davante Adams", 0, 2, 14.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Kyren Williams", 0, 1, 14.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Rhamondre Stevenson", 2, 1, 13.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Jarrett Stidham", 3, 0, 13.7m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Stefon Diggs", 2, 2, 12.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Courtland Sutton", 3, 2, 10.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Hunter Henry", 2, 3, 10.4m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Name", "ProjectedPoints" },
                values: new object[] { "Kayshon Boutte", 9.2m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "AJ Barner", 1, 3, 9.0m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "TreVeyon Henderson", 2, 1, 8.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Pat Bryant", 3, 2, 8.4m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Jason Myers", 1, 4, 8.1m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Cooper Kupp", 1, 2, 8.1m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Wil Lutz", 3, 4, 7.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Harrison Mevis", 0, 4, 7.0m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Andy Borregales", 2, 4, 6.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Colby Parkinson", 0, 3, 6.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Name", "ProjectedPoints" },
                values: new object[] { "Rashid Shaheed", 5.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 26,
                column: "ProjectedPoints",
                value: 5.5m);

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "Position", "ProjectedPoints" },
                values: new object[] { "Evan Engram", 3, 5.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Name", "NflTeam", "ProjectedPoints" },
                values: new object[] { "Tyler Higbee", 0, 5.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Jaleel McLaughlin", 3, 1, 4.6m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Name", "NflTeam", "ProjectedPoints" },
                values: new object[] { "Jordan Whittington", 0, 4.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Marvin Mims Jr.", 3, 2, 4.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Name", "NflTeam", "ProjectedPoints" },
                values: new object[] { "Lil'Jordan Humphrey", 3, 4.5m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "DeMario Douglas", 2, 2, 4.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Name", "ProjectedPoints" },
                values: new object[] { "Mack Hollins", 4.2m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Terrance Ferguson", 0, 3, 3.9m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Kyle Williams", 2, 2, 3.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Austin Hooper", 2, 3, 3.0m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Konata Mumpfield", 0, 2, 2.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Name", "NflTeam", "Position", "ProjectedPoints" },
                values: new object[] { "Troy Franklin", 3, 2, 2.3m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Name", "ProjectedPoints" },
                values: new object[] { "Tyler Badie", 2.1m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Name", "NflTeam", "ProjectedPoints" },
                values: new object[] { "Adam Trautman", 3, 2.0m });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Name", "ProjectedPoints" },
                values: new object[] { "George Holani", 1.9m });

            migrationBuilder.InsertData(
                table: "NflPlayers",
                columns: new[] { "Id", "ExtraPointsMade", "FieldGoalsMade", "FumblesLost", "Interceptions", "Name", "NflTeam", "PassTDs", "PassYards", "Position", "ProjectedPoints", "RecTDs", "RecYards", "Receptions", "RushTDs", "RushYards" },
                values: new object[] { 43, 0, 0, 0, 0, "Jake Bobo", 1, 0, 0, 2, 1.5m, 0, 0, 0, 0, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DropColumn(
                name: "ProjectedPoints",
                table: "NflPlayers");

            migrationBuilder.DropColumn(
                name: "ProjectedPoints",
                table: "NflDefenses");

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NflTeam",
                value: 3);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NflTeam",
                value: 1);

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NflTeam",
                value: 2);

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Kyren Williams", 0, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Matthew Stafford", 0, 0 });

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
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Drake Maye", 2 });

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Cooper Kupp", 0, 2 });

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "RJ Harvey", 3, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 15,
                column: "Name",
                value: "Stefon Diggs");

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jason Myers", 1, 4 });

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "TreVeyon Henderson", 2, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Zach Charbonnet", 1, 1 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Demario Douglas", 2, 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 25,
                column: "Name",
                value: "Tyler Lockett");

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Name", "Position" },
                values: new object[] { "Marvin Mims Jr.", 2 });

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Chad Ryland", 2, 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Demarcus Robinson", 0 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Wil Lutz", 3, 4 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 34,
                column: "Name",
                value: "Ja'Lynn Polk");

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Jake Bobo", 1, 2 });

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
                columns: new[] { "Name", "NflTeam", "Position" },
                values: new object[] { "Antonio Gibson", 2, 1 });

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
                column: "Name",
                value: "Javonte Williams");

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Name", "NflTeam" },
                values: new object[] { "Austin Hooper", 2 });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 42,
                column: "Name",
                value: "Kenny McIntosh");
        }
    }
}
