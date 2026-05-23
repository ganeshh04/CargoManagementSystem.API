using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSpecialCargo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SpecialCargos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    CargoType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HandlingInstructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StorageRequirement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialCargos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpecialCargos_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SpecialCargos_BookingId",
                table: "SpecialCargos",
                column: "BookingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SpecialCargos");
        }
    }
}
