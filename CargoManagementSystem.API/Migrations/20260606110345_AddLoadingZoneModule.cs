using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddLoadingZoneModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AircraftLoadingZones_FlightId",
                table: "AircraftLoadingZones");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "AircraftLoadingZones",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ZoneName",
                table: "AircraftLoadingZones",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftLoadingZones_FlightId_Zone",
                table: "AircraftLoadingZones",
                columns: new[] { "FlightId", "Zone" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AircraftLoadingZones_FlightId_Zone",
                table: "AircraftLoadingZones");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "AircraftLoadingZones");

            migrationBuilder.DropColumn(
                name: "ZoneName",
                table: "AircraftLoadingZones");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftLoadingZones_FlightId",
                table: "AircraftLoadingZones",
                column: "FlightId");
        }
    }
}
