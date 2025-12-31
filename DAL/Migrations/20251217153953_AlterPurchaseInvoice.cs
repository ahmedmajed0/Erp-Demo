using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterPurchaseInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "TbPurchaseInvoices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_WarehouseId",
                table: "TbPurchaseInvoices",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoices_TbWarehouses_WarehouseId",
                table: "TbPurchaseInvoices",
                column: "WarehouseId",
                principalTable: "TbWarehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoices_TbWarehouses_WarehouseId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_WarehouseId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "TbPurchaseInvoices");
        }
    }
}
