using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCargoAcceptance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CargoAcceptances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SecurityChecked = table.Column<bool>(type: "bit", nullable: false),
                    CargoScreened = table.Column<bool>(type: "bit", nullable: false),
                    DangerousGoodsValidated = table.Column<bool>(type: "bit", nullable: false),
                    PackagingVerified = table.Column<bool>(type: "bit", nullable: false),
                    DocumentationVerified = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcceptedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoAcceptances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CargoAcceptances_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CargoAcceptances_BookingId",
                table: "CargoAcceptances",
                column: "BookingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CargoAcceptances");
        }
    }
}
