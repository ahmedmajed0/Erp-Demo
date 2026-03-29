using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterPurChaseReturnTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturns_OrganizationId",
                table: "TbPurchaseReturns");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbPurchaseReturnItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbPurchaseReturnItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "ReturnedQuantity",
                table: "TbPurchaseReturnItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturns_OrganizationId_IsDeleted_ReturnDateUtc_ReferenceCode",
                table: "TbPurchaseReturns",
                columns: new[] { "OrganizationId", "IsDeleted", "ReturnDateUtc", "ReferenceCode" });

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturns_OrganizationId_ReferenceCode",
                table: "TbPurchaseReturns",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturnItems_IsDeleted_PurchaseReturnId",
                table: "TbPurchaseReturnItems",
                columns: new[] { "IsDeleted", "PurchaseReturnId" });

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoiceItems_IsDeleted_PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems",
                columns: new[] { "IsDeleted", "PurchaseInvoiceId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturns_OrganizationId_IsDeleted_ReturnDateUtc_ReferenceCode",
                table: "TbPurchaseReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturns_OrganizationId_ReferenceCode",
                table: "TbPurchaseReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturnItems_IsDeleted_PurchaseReturnId",
                table: "TbPurchaseReturnItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoiceItems_IsDeleted_PurchaseInvoiceId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbPurchaseReturnItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReturnedQuantity",
                table: "TbPurchaseReturnItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbPurchaseReturnItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturns_OrganizationId",
                table: "TbPurchaseReturns",
                column: "OrganizationId");
        }
    }
}
