using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSalesQuotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesQuotes_OrganizationId",
                table: "TbSalesQuotes");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseOrders");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbSalesQuoteItems");

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                table: "TbSalesQuotes",
                newName: "IssueDateUtc");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "TbSalesQuotes",
                newName: "DueDateUtc");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesQuoteItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesQuotes_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbSalesQuotes",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc", "ReferenceCode" });

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesQuotes_OrganizationId_ReferenceCode",
                table: "TbSalesQuotes",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbPurchaseOrders",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc", "ReferenceCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesQuotes_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbSalesQuotes");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesQuotes_OrganizationId_ReferenceCode",
                table: "TbSalesQuotes");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbPurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "IssueDateUtc",
                table: "TbSalesQuotes",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "DueDateUtc",
                table: "TbSalesQuotes",
                newName: "DueDate");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesQuoteItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbSalesQuoteItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesQuotes_OrganizationId",
                table: "TbSalesQuotes",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseOrders",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc" });
        }
    }
}
