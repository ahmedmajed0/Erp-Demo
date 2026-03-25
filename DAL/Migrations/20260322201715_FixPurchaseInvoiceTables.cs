using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixPurchaseInvoiceTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbPurchaseInvoices_InvoiceId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "TbPurchaseInvoices",
                newName: "SupplierVATNumber");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "TbPurchaseInvoiceItems",
                newName: "PurchaseInvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_TbPurchaseInvoiceItems_InvoiceId",
                table: "TbPurchaseInvoiceItems",
                newName: "IX_TbPurchaseInvoiceItems_PurchaseInvoiceId");

            migrationBuilder.AddColumn<string>(
                name: "SupplierName",
                table: "TbPurchaseInvoices",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "TbPurchaseInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems",
                column: "PurchaseInvoiceId",
                principalTable: "TbPurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "SupplierName",
                table: "TbPurchaseInvoices");

            migrationBuilder.RenameColumn(
                name: "SupplierVATNumber",
                table: "TbPurchaseInvoices",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems",
                newName: "InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_TbPurchaseInvoiceItems_PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems",
                newName: "IX_TbPurchaseInvoiceItems_InvoiceId");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "TbPurchaseInvoiceItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbPurchaseInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbPurchaseInvoices_InvoiceId",
                table: "TbPurchaseInvoiceItems",
                column: "InvoiceId",
                principalTable: "TbPurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
