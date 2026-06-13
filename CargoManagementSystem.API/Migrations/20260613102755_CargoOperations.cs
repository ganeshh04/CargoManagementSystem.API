using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class CargoOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AcceptedDate",
                table: "CargoAcceptances",
                newName: "AcceptedAt");

            migrationBuilder.AlterColumn<string>(
                name: "StorageLocation",
                table: "WarehouseCargos",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DamageRemarks",
                table: "WarehouseCargos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckOutTime",
                table: "WarehouseCargos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckedInBy",
                table: "WarehouseCargos",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DamageDescription",
                table: "WarehouseCargos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Pieces",
                table: "WarehouseCargos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReleaseTime",
                table: "WarehouseCargos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScannedAt",
                table: "WarehouseCargos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "WarehouseCargos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "CargoAcceptances",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AcceptanceLocation",
                table: "CargoAcceptances",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AcceptedBy",
                table: "CargoAcceptances",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ActualPieces",
                table: "CargoAcceptances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ActualWeight",
                table: "CargoAcceptances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Condition",
                table: "CargoAcceptances",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "CargoAcceptances",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckOutTime",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "CheckedInBy",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "DamageDescription",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "Pieces",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "ReleaseTime",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "ScannedAt",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "WarehouseCargos");

            migrationBuilder.DropColumn(
                name: "AcceptanceLocation",
                table: "CargoAcceptances");

            migrationBuilder.DropColumn(
                name: "AcceptedBy",
                table: "CargoAcceptances");

            migrationBuilder.DropColumn(
                name: "ActualPieces",
                table: "CargoAcceptances");

            migrationBuilder.DropColumn(
                name: "ActualWeight",
                table: "CargoAcceptances");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "CargoAcceptances");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "CargoAcceptances");

            migrationBuilder.RenameColumn(
                name: "AcceptedAt",
                table: "CargoAcceptances",
                newName: "AcceptedDate");

            migrationBuilder.AlterColumn<string>(
                name: "StorageLocation",
                table: "WarehouseCargos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "DamageRemarks",
                table: "WarehouseCargos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Remarks",
                table: "CargoAcceptances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
