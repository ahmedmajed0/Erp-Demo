using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterTbProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsService",
                table: "TbProducts",
                newName: "AffectsInventory");

            migrationBuilder.AddColumn<Guid>(
                name: "COGSAccountId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductType",
                table: "TbProducts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "SalesAccountId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_COGSAccountId",
                table: "TbProducts",
                column: "COGSAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_SalesAccountId",
                table: "TbProducts",
                column: "SalesAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbChartOfAccounts_COGSAccountId",
                table: "TbProducts",
                column: "COGSAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbChartOfAccounts_SalesAccountId",
                table: "TbProducts",
                column: "SalesAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbChartOfAccounts_COGSAccountId",
                table: "TbProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbChartOfAccounts_SalesAccountId",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_COGSAccountId",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_SalesAccountId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "COGSAccountId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "SalesAccountId",
                table: "TbProducts");

            migrationBuilder.RenameColumn(
                name: "AffectsInventory",
                table: "TbProducts",
                newName: "IsService");
        }
    }
}
