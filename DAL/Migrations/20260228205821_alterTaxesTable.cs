using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterTaxesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AccountId",
                table: "TbTaxes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_AccountId",
                table: "TbTaxes",
                column: "AccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbTaxes_TbChartOfAccounts_AccountId",
                table: "TbTaxes",
                column: "AccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbTaxes_TbChartOfAccounts_AccountId",
                table: "TbTaxes");

            migrationBuilder.DropIndex(
                name: "IX_TbTaxes_AccountId",
                table: "TbTaxes");

            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "TbTaxes");
        }
    }
}
