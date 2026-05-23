using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pricings_BookingId",
                table: "Pricings");

            migrationBuilder.CreateIndex(
                name: "IX_Pricings_BookingId",
                table: "Pricings",
                column: "BookingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Pricings_BookingId",
                table: "Pricings");

            migrationBuilder.CreateIndex(
                name: "IX_Pricings_BookingId",
                table: "Pricings",
                column: "BookingId");
        }
    }
}
