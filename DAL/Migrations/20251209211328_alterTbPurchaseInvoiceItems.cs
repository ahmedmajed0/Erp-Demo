using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterTbPurchaseInvoiceItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "POReferenceCode",
                table: "TbPurchaseInvoices");

            migrationBuilder.RenameColumn(
                name: "Tax",
                table: "TbPurchaseInvoiceItems",
                newName: "TaxRate");

            migrationBuilder.RenameColumn(
                name: "Discount",
                table: "TbPurchaseInvoiceItems",
                newName: "TaxAmount");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "TbTaxes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "SupplyDate",
                table: "TbPurchaseInvoices",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "ConvertedFromPOId",
                table: "TbPurchaseInvoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TbPurchaseInvoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "TbPurchaseInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountRate",
                table: "TbPurchaseInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "DiscountType",
                table: "TbPurchaseInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ProductDescription",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductName",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductSKU",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SubTotal",
                table: "TbPurchaseInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "TaxId",
                table: "TbPurchaseInvoiceItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbPurchaseInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UnitOfMeasure",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoiceItems_TaxId",
                table: "TbPurchaseInvoiceItems",
                column: "TaxId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbTaxes_TaxId",
                table: "TbPurchaseInvoiceItems",
                column: "TaxId",
                principalTable: "TbTaxes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoiceItems_TbTaxes_TaxId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoiceItems_TaxId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "TbTaxes");

            migrationBuilder.DropColumn(
                name: "ConvertedFromPOId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "DiscountRate",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "DiscountType",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "ProductDescription",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "ProductName",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "ProductSKU",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "SubTotal",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "UnitOfMeasure",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.RenameColumn(
                name: "TaxRate",
                table: "TbPurchaseInvoiceItems",
                newName: "Tax");

            migrationBuilder.RenameColumn(
                name: "TaxAmount",
                table: "TbPurchaseInvoiceItems",
                newName: "Discount");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SupplyDate",
                table: "TbPurchaseInvoices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "POReferenceCode",
                table: "TbPurchaseInvoices",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
