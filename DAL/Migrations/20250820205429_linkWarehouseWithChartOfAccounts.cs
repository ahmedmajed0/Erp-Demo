using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class linkWarehouseWithChartOfAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AccountId",
                table: "TbWarehouses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_AccountId",
                table: "TbWarehouses",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbWarehouses_TbChartOfAccounts_AccountId",
                table: "TbWarehouses",
                column: "AccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbWarehouses_TbChartOfAccounts_AccountId",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouses_AccountId",
                table: "TbWarehouses");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "TbWarehouses");
        }
    }
}
