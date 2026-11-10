using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class FlightXminToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // xmin is a Postgres system column that exists on every table already,
            // so the old bigint RowVersion column is simply dropped.
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Flights");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "RowVersion",
                table: "Flights",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
