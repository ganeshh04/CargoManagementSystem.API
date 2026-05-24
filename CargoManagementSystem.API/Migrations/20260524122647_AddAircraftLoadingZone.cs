using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAircraftLoadingZone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AircraftLoadingZoneId",
                table: "ULDs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AircraftLoadingZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    Zone = table.Column<int>(type: "int", nullable: false),
                    MaxWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftLoadingZones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AircraftLoadingZones_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ULDs_AircraftLoadingZoneId",
                table: "ULDs",
                column: "AircraftLoadingZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftLoadingZones_FlightId",
                table: "AircraftLoadingZones",
                column: "FlightId");

            migrationBuilder.AddForeignKey(
                name: "FK_ULDs_AircraftLoadingZones_AircraftLoadingZoneId",
                table: "ULDs",
                column: "AircraftLoadingZoneId",
                principalTable: "AircraftLoadingZones",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ULDs_AircraftLoadingZones_AircraftLoadingZoneId",
                table: "ULDs");

            migrationBuilder.DropTable(
                name: "AircraftLoadingZones");

            migrationBuilder.DropIndex(
                name: "IX_ULDs_AircraftLoadingZoneId",
                table: "ULDs");

            migrationBuilder.DropColumn(
                name: "AircraftLoadingZoneId",
                table: "ULDs");
        }
    }
}
