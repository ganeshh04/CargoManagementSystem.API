using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class Aircratft : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Flights_FlightId1",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ULDs_Flights_FlightId1",
                table: "ULDs");

            migrationBuilder.DropIndex(
                name: "IX_ULDs_FlightId1",
                table: "ULDs");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_FlightId1",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "FlightId1",
                table: "ULDs");

            migrationBuilder.DropColumn(
                name: "FlightId1",
                table: "Bookings");

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Aircrafts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AircraftType",
                table: "Aircrafts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Aircrafts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "IATACode",
                table: "Aircrafts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Manufacturer",
                table: "Aircrafts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "MaxPayload",
                table: "Aircrafts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ULDPositions",
                table: "Aircrafts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "YearManufactured",
                table: "Aircrafts",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Aircrafts");

            migrationBuilder.DropColumn(
                name: "IATACode",
                table: "Aircrafts");

            migrationBuilder.DropColumn(
                name: "Manufacturer",
                table: "Aircrafts");

            migrationBuilder.DropColumn(
                name: "MaxPayload",
                table: "Aircrafts");

            migrationBuilder.DropColumn(
                name: "ULDPositions",
                table: "Aircrafts");

            migrationBuilder.DropColumn(
                name: "YearManufactured",
                table: "Aircrafts");

            migrationBuilder.AddColumn<int>(
                name: "FlightId1",
                table: "ULDs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FlightId1",
                table: "Bookings",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Aircrafts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "AircraftType",
                table: "Aircrafts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_ULDs_FlightId1",
                table: "ULDs",
                column: "FlightId1");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_FlightId1",
                table: "Bookings",
                column: "FlightId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Flights_FlightId1",
                table: "Bookings",
                column: "FlightId1",
                principalTable: "Flights",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ULDs_Flights_FlightId1",
                table: "ULDs",
                column: "FlightId1",
                principalTable: "Flights",
                principalColumn: "Id");
        }
    }
}
