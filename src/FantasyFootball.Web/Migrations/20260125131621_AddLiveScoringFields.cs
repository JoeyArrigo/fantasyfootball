using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyFootball.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddLiveScoringFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FantasyPoints",
                table: "NflPlayers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SportsRadarId",
                table: "NflPlayers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FantasyPoints",
                table: "NflDefenses",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TeamAlias",
                table: "NflDefenses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FantasyPoints", "TeamAlias" },
                values: new object[] { 0m, "NE" });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FantasyPoints", "TeamAlias" },
                values: new object[] { 0m, "DEN" });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FantasyPoints", "TeamAlias" },
                values: new object[] { 0m, "LA" });

            migrationBuilder.UpdateData(
                table: "NflDefenses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FantasyPoints", "TeamAlias" },
                values: new object[] { 0m, "SEA" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "6215db71-1e13-4c62-8f14-2005d33dee47" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "111be44d-7bc2-4cad-934d-c9e946293b2f" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "22ee9bac-a64c-4d44-94fc-51d775465b3b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "d0c0630e-8925-4b81-a32b-e4146d95f01f" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "ade43b1a-0601-4672-83b6-d246bc066a19" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "13d826c5-9b22-4e0a-a877-02d8c84c546b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "fc6dbb83-b2b1-4962-b793-e79b2378b525" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "e7d6ae25-bf15-4660-8b37-c37716551de3" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "19d44771-8f1d-4127-9b7d-230da137f15d" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "6260e78a-64e2-4f7e-9bf8-39948a17a370" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, null });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "a1c40664-b265-4083-aad2-54b4c734f2c5" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "b55ae5ba-593f-4560-9cab-14e10698e01d" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "705899da-3c20-4bc3-b5d0-2e6e40655131" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "9c054866-5e6c-460b-9af3-ebf91e7d0a3e" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "e96127b4-d381-43d4-b0ae-8790c706756f" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "0d9788e6-03ee-416d-8ba2-deb57037d209" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "2858209e-4aa7-4539-9901-99a4d881229c" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "7af4c94b-529b-4403-ab66-2bfed3fcf0c7" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "2806e915-c46f-492f-8a29-71d3a85e5620" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "c4cf84d0-6022-4ac1-a9ba-85587921c53f" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "663ada70-0717-11ef-94de-1b2fbd1e412b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "80dce1ba-c997-47e6-a37e-e92fefcbdc1b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "1ea7affb-e5e7-491a-aaa3-55e200b2eb48" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "e1ecc660-cc9f-11ec-952e-a10f2c98fc4d" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "93ba1da2-3679-4ddc-9687-0802349f9ee2" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "e21365af-8d66-416e-b0a5-8816d18fcfd9" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "0df7912d-9e81-47ea-b4f7-d04986df4ee8" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "60b4ded0-f321-11ed-ab27-e38fa04fd6c0" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "7cc58a3b-157a-4f43-a7de-5bc403f9ce6b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "fcd780e6-6d43-4c2e-b740-59ae09911345" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "b7f930af-ddd2-4a48-9617-96bda81b0334" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "962496d4-9ffa-471b-8dd2-fc5e60fee84b" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, null });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "fdfc7b8e-a202-4459-91f8-be6e053e5d29" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "3aa9330e-5201-4e99-ba55-0102f76bfe05" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "90c2a93f-d837-4e1b-b57c-56648903a8db" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "ccb6d700-ac74-4f6b-9f86-d1aa74d0c318" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, null });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "e62678b9-9816-420f-bf86-398e7fea7063" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "4e14183b-f974-4745-9d7f-8f5eb2a92a7d" });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, null });

            migrationBuilder.UpdateData(
                table: "NflPlayers",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "FantasyPoints", "SportsRadarId" },
                values: new object[] { 0m, "7d80dd50-e9f5-11ed-9c34-3f26f2e7ed88" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FantasyPoints",
                table: "NflPlayers");

            migrationBuilder.DropColumn(
                name: "SportsRadarId",
                table: "NflPlayers");

            migrationBuilder.DropColumn(
                name: "FantasyPoints",
                table: "NflDefenses");

            migrationBuilder.DropColumn(
                name: "TeamAlias",
                table: "NflDefenses");
        }
    }
}
