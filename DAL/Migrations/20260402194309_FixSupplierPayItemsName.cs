using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixSupplierPayItemsName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbSupplierPaymenttems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbSupplierPaymenttems");

            migrationBuilder.DropForeignKey(
                name: "FK_TbSupplierPaymenttems_TbSupplierPayments_PaymentId",
                table: "TbSupplierPaymenttems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TbSupplierPaymenttems",
                table: "TbSupplierPaymenttems");

            migrationBuilder.RenameTable(
                name: "TbSupplierPaymenttems",
                newName: "TbSupplierPaymentItems");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymenttems_PurchaseInvoiceId",
                table: "TbSupplierPaymentItems",
                newName: "IX_TbSupplierPaymentItems_PurchaseInvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymenttems_PaymentId",
                table: "TbSupplierPaymentItems",
                newName: "IX_TbSupplierPaymentItems_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymenttems_IsDeleted_PaymentId",
                table: "TbSupplierPaymentItems",
                newName: "IX_TbSupplierPaymentItems_IsDeleted_PaymentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TbSupplierPaymentItems",
                table: "TbSupplierPaymentItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbSupplierPaymentItems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbSupplierPaymentItems",
                column: "PurchaseInvoiceId",
                principalTable: "TbPurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbSupplierPaymentItems_TbSupplierPayments_PaymentId",
                table: "TbSupplierPaymentItems",
                column: "PaymentId",
                principalTable: "TbSupplierPayments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbSupplierPaymentItems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbSupplierPaymentItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TbSupplierPaymentItems_TbSupplierPayments_PaymentId",
                table: "TbSupplierPaymentItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TbSupplierPaymentItems",
                table: "TbSupplierPaymentItems");

            migrationBuilder.RenameTable(
                name: "TbSupplierPaymentItems",
                newName: "TbSupplierPaymenttems");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymentItems_PurchaseInvoiceId",
                table: "TbSupplierPaymenttems",
                newName: "IX_TbSupplierPaymenttems_PurchaseInvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymentItems_PaymentId",
                table: "TbSupplierPaymenttems",
                newName: "IX_TbSupplierPaymenttems_PaymentId");

            migrationBuilder.RenameIndex(
                name: "IX_TbSupplierPaymentItems_IsDeleted_PaymentId",
                table: "TbSupplierPaymenttems",
                newName: "IX_TbSupplierPaymenttems_IsDeleted_PaymentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TbSupplierPaymenttems",
                table: "TbSupplierPaymenttems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbSupplierPaymenttems_TbPurchaseInvoices_PurchaseInvoiceId",
                table: "TbSupplierPaymenttems",
                column: "PurchaseInvoiceId",
                principalTable: "TbPurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbSupplierPaymenttems_TbSupplierPayments_PaymentId",
                table: "TbSupplierPaymenttems",
                column: "PaymentId",
                principalTable: "TbSupplierPayments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
