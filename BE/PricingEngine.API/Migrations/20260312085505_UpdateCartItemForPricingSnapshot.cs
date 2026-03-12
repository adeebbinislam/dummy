using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PricingEngine.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCartItemForPricingSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_CartItem_UnitPrice",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "PricingSource",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "CartItems");

            migrationBuilder.AlterColumn<decimal>(
                name: "LineTotal",
                table: "CartItems",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriceSource",
                table: "CartItems",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "PricingReferenceId",
                table: "CartItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ResolvedUnitPrice",
                table: "CartItems",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CartItem_ResolvedUnitPrice",
                table: "CartItems",
                sql: "\"ResolvedUnitPrice\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_CartItem_ResolvedUnitPrice",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "PriceSource",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "PricingReferenceId",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "ResolvedUnitPrice",
                table: "CartItems");

            migrationBuilder.AlterColumn<decimal>(
                name: "LineTotal",
                table: "CartItems",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AddColumn<string>(
                name: "PricingSource",
                table: "CartItems",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "CartItems",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CartItem_UnitPrice",
                table: "CartItems",
                sql: "\"UnitPrice\" IS NULL OR \"UnitPrice\" >= 0");
        }
    }
}
