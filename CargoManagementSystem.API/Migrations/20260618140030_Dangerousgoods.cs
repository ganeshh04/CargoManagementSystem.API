using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoManagementSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class Dangerousgoods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "DangerousGoods",
                newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "UNNumber",
                table: "DangerousGoods",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Restrictions",
                table: "DangerousGoods",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PackagingInstruction",
                table: "DangerousGoods",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "DangerousGoods",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DeclarationSigned",
                table: "DangerousGoods",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "NetQuantity",
                table: "DangerousGoods",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PackageType",
                table: "DangerousGoods",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PackingGroup",
                table: "DangerousGoods",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProperShippingName",
                table: "DangerousGoods",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "DangerousGoods",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "DeclarationSigned",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "NetQuantity",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "PackageType",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "PackingGroup",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "ProperShippingName",
                table: "DangerousGoods");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "DangerousGoods");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "DangerousGoods",
                newName: "CreatedDate");

            migrationBuilder.AlterColumn<string>(
                name: "UNNumber",
                table: "DangerousGoods",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Restrictions",
                table: "DangerousGoods",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "PackagingInstruction",
                table: "DangerousGoods",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
