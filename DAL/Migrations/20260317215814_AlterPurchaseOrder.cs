using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterPurchaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseOrderItems_TbPurchaseOrders_OrderId",
                table: "TbPurchaseOrderItems");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbPurchaseOrderItems");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "TbPurchaseOrderItems",
                newName: "PurchaseOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_TbPurchaseOrderItems_OrderId",
                table: "TbPurchaseOrderItems",
                newName: "IX_TbPurchaseOrderItems_PurchaseOrderId");

            migrationBuilder.AddColumn<string>(
                name: "SupplierName",
                table: "TbPurchaseOrders",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SupplierVATNumber",
                table: "TbPurchaseOrders",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseOrderItems_TbPurchaseOrders_PurchaseOrderId",
                table: "TbPurchaseOrderItems",
                column: "PurchaseOrderId",
                principalTable: "TbPurchaseOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseOrderItems_TbPurchaseOrders_PurchaseOrderId",
                table: "TbPurchaseOrderItems");

            migrationBuilder.DropColumn(
                name: "SupplierName",
                table: "TbPurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierVATNumber",
                table: "TbPurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "PurchaseOrderId",
                table: "TbPurchaseOrderItems",
                newName: "OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_TbPurchaseOrderItems_PurchaseOrderId",
                table: "TbPurchaseOrderItems",
                newName: "IX_TbPurchaseOrderItems_OrderId");

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbPurchaseOrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseOrderItems_TbPurchaseOrders_OrderId",
                table: "TbPurchaseOrderItems",
                column: "OrderId",
                principalTable: "TbPurchaseOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
