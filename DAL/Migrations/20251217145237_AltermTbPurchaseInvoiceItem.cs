using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AltermTbPurchaseInvoiceItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbWarehouses_WarehouseId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoiceItems_WarehouseId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbPurchaseInvoiceItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbPurchaseInvoiceItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "TbPurchaseInvoiceItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoiceItems_WarehouseId",
                table: "TbPurchaseInvoiceItems",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbWarehouses_WarehouseId",
                table: "TbPurchaseInvoiceItems",
                column: "WarehouseId",
                principalTable: "TbWarehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
