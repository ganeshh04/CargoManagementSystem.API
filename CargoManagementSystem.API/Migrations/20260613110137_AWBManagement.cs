using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class AWBManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PlanDate",
                table: "FlightPlans",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<decimal>(
                name: "AftZoneWeight",
                table: "FlightPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "AlternateAirport",
                table: "FlightPlans",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CruiseAltitude",
                table: "FlightPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CruiseSpeed",
                table: "FlightPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedFuelBurn",
                table: "FlightPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinalizedAt",
                table: "FlightPlans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FlightLevel",
                table: "FlightPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ForwardZoneWeight",
                table: "FlightPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FuelLoad",
                table: "FlightPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsBalanced",
                table: "FlightPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MidZoneWeight",
                table: "FlightPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "FlightPlans",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Route",
                table: "FlightPlans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "ShipperPhone",
                table: "AWBs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ShipperName",
                table: "AWBs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ShipperAddress",
                table: "AWBs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneePhone",
                table: "AWBs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneeName",
                table: "AWBs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneeAddress",
                table: "AWBs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AWBNumber",
                table: "AWBs",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CargoDescription",
                table: "AWBs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "AWBs",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Destination",
                table: "AWBs",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FlightNumber",
                table: "AWBs",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FuelSurcharge",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "IssueDate",
                table: "AWBs",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "AWBs",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Pieces",
                table: "AWBs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SecurityCharge",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Tax",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCharges",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightCharge",
                table: "AWBs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AftZoneWeight",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "AlternateAirport",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "CruiseAltitude",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "CruiseSpeed",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "EstimatedFuelBurn",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "FinalizedAt",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "FlightLevel",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "ForwardZoneWeight",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "FuelLoad",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "IsBalanced",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "MidZoneWeight",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "Route",
                table: "FlightPlans");

            migrationBuilder.DropColumn(
                name: "CargoDescription",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Destination",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "FlightNumber",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "FuelSurcharge",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "IssueDate",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Pieces",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "SecurityCharge",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Tax",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "TotalCharges",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "AWBs");

            migrationBuilder.DropColumn(
                name: "WeightCharge",
                table: "AWBs");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "FlightPlans",
                newName: "PlanDate");

            migrationBuilder.AlterColumn<string>(
                name: "ShipperPhone",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ShipperName",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ShipperAddress",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneePhone",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneeName",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "ConsigneeAddress",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "AWBNumber",
                table: "AWBs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }
    }
}
