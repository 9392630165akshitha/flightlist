using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FlightList.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DestinationCities",
                columns: table => new
                {
                    DestinationCityId = table.Column<string>(type: "TEXT", nullable: false),
                    ToCity = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinationCities", x => x.DestinationCityId);
                });

            migrationBuilder.CreateTable(
                name: "SourceCities",
                columns: table => new
                {
                    SourceCityId = table.Column<string>(type: "TEXT", nullable: false),
                    FromCity = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SourceCities", x => x.SourceCityId);
                });

            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    FlightId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FlightNumber = table.Column<string>(type: "TEXT", nullable: false),
                    SourceCityId = table.Column<string>(type: "TEXT", nullable: false),
                    DestinationCityId = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Price = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.FlightId);
                    table.ForeignKey(
                        name: "FK_Flights_DestinationCities_DestinationCityId",
                        column: x => x.DestinationCityId,
                        principalTable: "DestinationCities",
                        principalColumn: "DestinationCityId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Flights_SourceCities_SourceCityId",
                        column: x => x.SourceCityId,
                        principalTable: "SourceCities",
                        principalColumn: "SourceCityId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DestinationCities",
                columns: new[] { "DestinationCityId", "ToCity" },
                values: new object[,]
                {
                    { "C", "Chicago" },
                    { "D", "Dubai" },
                    { "H", "Hong Kong" },
                    { "L", "London" },
                    { "N", "New York" },
                    { "P", "Paris" },
                    { "S", "San Franciscoo" },
                    { "T", "Tokyo" }
                });

            migrationBuilder.InsertData(
                table: "SourceCities",
                columns: new[] { "SourceCityId", "FromCity" },
                values: new object[,]
                {
                    { "C", "Chicago" },
                    { "D", "Dubai" },
                    { "H", "Hong Kong" },
                    { "L", "London" },
                    { "N", "New York" },
                    { "P", "Paris" },
                    { "S", "San Franciscoo" },
                    { "T", "Tokyo" }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "Date", "DestinationCityId", "FlightNumber", "Price", "SourceCityId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "N", "UA3321", 235, "C" },
                    { 2, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "L", "QA1078", 590, "D" },
                    { 3, new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "S", "CA9087", 900, "H" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Flights_DestinationCityId",
                table: "Flights",
                column: "DestinationCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_SourceCityId",
                table: "Flights",
                column: "SourceCityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "DestinationCities");

            migrationBuilder.DropTable(
                name: "SourceCities");
        }
    }
}
