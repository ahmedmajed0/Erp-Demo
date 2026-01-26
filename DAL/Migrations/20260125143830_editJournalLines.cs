using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class editJournalLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomerId",
                table: "TbJournalEntryLines",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierId",
                table: "TbJournalEntryLines",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbJournalEntryLines_CustomerId",
                table: "TbJournalEntryLines",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbJournalEntryLines_SupplierId",
                table: "TbJournalEntryLines",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbJournalEntryLines_TbCustomers_CustomerId",
                table: "TbJournalEntryLines",
                column: "CustomerId",
                principalTable: "TbCustomers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbJournalEntryLines_TbSuppliers_SupplierId",
                table: "TbJournalEntryLines",
                column: "SupplierId",
                principalTable: "TbSuppliers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbJournalEntryLines_TbCustomers_CustomerId",
                table: "TbJournalEntryLines");

            migrationBuilder.DropForeignKey(
                name: "FK_TbJournalEntryLines_TbSuppliers_SupplierId",
                table: "TbJournalEntryLines");

            migrationBuilder.DropIndex(
                name: "IX_TbJournalEntryLines_CustomerId",
                table: "TbJournalEntryLines");

            migrationBuilder.DropIndex(
                name: "IX_TbJournalEntryLines_SupplierId",
                table: "TbJournalEntryLines");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "TbJournalEntryLines");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "TbJournalEntryLines");
        }
    }
}
