using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddRefrenceCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "SalesAccountId",
                table: "TbProducts");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceCode",
                table: "TbJournalEntries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ReferenceId",
                table: "TbJournalEntries",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "ReferenceType",
                table: "TbJournalEntries",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceCode",
                table: "TbJournalEntries");

            migrationBuilder.DropColumn(
                name: "ReferenceId",
                table: "TbJournalEntries");

            migrationBuilder.DropColumn(
                name: "ReferenceType",
                table: "TbJournalEntries");

            migrationBuilder.AddColumn<Guid>(
                name: "COGSAccountId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: true);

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
    }
}
