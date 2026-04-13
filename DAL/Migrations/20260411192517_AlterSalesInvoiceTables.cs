using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSalesInvoiceTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoices_OrganizationId",
                table: "TbSalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoiceItems_SalesInvoiceId",
                table: "TbSalesInvoiceItems");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "TbSalesInvoices");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbSalesInvoiceItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesInvoiceItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoices_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbSalesInvoices",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc", "ReferenceCode" });

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoices_OrganizationId_ReferenceCode",
                table: "TbSalesInvoices",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoiceItems_SalesInvoiceId_IsDeleted",
                table: "TbSalesInvoiceItems",
                columns: new[] { "SalesInvoiceId", "IsDeleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoices_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbSalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoices_OrganizationId_ReferenceCode",
                table: "TbSalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoiceItems_SalesInvoiceId_IsDeleted",
                table: "TbSalesInvoiceItems");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TbSalesInvoices",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesInvoiceItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbSalesInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoices_OrganizationId",
                table: "TbSalesInvoices",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoiceItems_SalesInvoiceId",
                table: "TbSalesInvoiceItems",
                column: "SalesInvoiceId");
        }
    }
}
