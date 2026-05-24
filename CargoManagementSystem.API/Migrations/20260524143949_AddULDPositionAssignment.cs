using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddULDPositionAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULDs_AircraftZones_AircraftZoneId",
                table: "ULDs");

            migrationBuilder.DropTable(
                name: "AircraftZones");

            migrationBuilder.RenameColumn(
                name: "AircraftZoneId",
                table: "ULDs",
                newName: "FlightId1");

            migrationBuilder.RenameIndex(
                name: "IX_ULDs_AircraftZoneId",
                table: "ULDs",
                newName: "IX_ULDs_FlightId1");

            migrationBuilder.CreateTable(
                name: "ULDPositions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsOccupied = table.Column<bool>(type: "bit", nullable: false),
                    ULDId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ULDPositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ULDPositions_ULDs_ULDId",
                        column: x => x.ULDId,
                        principalTable: "ULDs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WeightBalances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    ZoneAWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ZoneBWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ZoneCWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsBalanced = table.Column<bool>(type: "bit", nullable: false),
                    FlightReady = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeightBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeightBalances_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ULDPositions_ULDId",
                table: "ULDPositions",
                column: "ULDId");

            migrationBuilder.CreateIndex(
                name: "IX_WeightBalances_FlightId",
                table: "WeightBalances",
                column: "FlightId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULDs_Flights_FlightId1",
                table: "ULDs",
                column: "FlightId1",
                principalTable: "Flights",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULDs_Flights_FlightId1",
                table: "ULDs");

            migrationBuilder.DropTable(
                name: "ULDPositions");

            migrationBuilder.DropTable(
                name: "WeightBalances");

            migrationBuilder.RenameColumn(
                name: "FlightId1",
                table: "ULDs",
                newName: "AircraftZoneId");

            migrationBuilder.RenameIndex(
                name: "IX_ULDs_FlightId1",
                table: "ULDs",
                newName: "IX_ULDs_AircraftZoneId");

            migrationBuilder.CreateTable(
                name: "AircraftZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    CurrentWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ZoneName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftZones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AircraftZones_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AircraftZones_FlightId",
                table: "AircraftZones",
                column: "FlightId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULDs_AircraftZones_AircraftZoneId",
                table: "ULDs",
                column: "AircraftZoneId",
                principalTable: "AircraftZones",
                principalColumn: "Id");
        }
    }
}
