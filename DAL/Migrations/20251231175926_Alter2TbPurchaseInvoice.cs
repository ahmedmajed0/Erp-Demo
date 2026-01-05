using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter2TbPurchaseInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbPurchaseInvoices_TbPaymentTerm_PaymentTermId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_PaymentTermId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TbPaymentTerm",
                table: "TbPaymentTerm");

            migrationBuilder.DropColumn(
                name: "PaymentTermId",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "TbPurchaseInvoices");

            migrationBuilder.RenameTable(
                name: "TbPaymentTerm",
                newName: "TbPaymentTerms");

            migrationBuilder.RenameIndex(
                name: "IX_TbPaymentTerm_IsDeleted",
                table: "TbPaymentTerms",
                newName: "IX_TbPaymentTerms_IsDeleted");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SupplyDate",
                table: "TbPurchaseInvoices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TbPaymentTerms",
                table: "TbPaymentTerms",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TbPaymentTerms",
                table: "TbPaymentTerms");

            migrationBuilder.RenameTable(
                name: "TbPaymentTerms",
                newName: "TbPaymentTerm");

            migrationBuilder.RenameIndex(
                name: "IX_TbPaymentTerms_IsDeleted",
                table: "TbPaymentTerm",
                newName: "IX_TbPaymentTerm_IsDeleted");

            migrationBuilder.AlterColumn<DateTime>(
                name: "SupplyDate",
                table: "TbPurchaseInvoices",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentTermId",
                table: "TbPurchaseInvoices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "TbPurchaseInvoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TbPaymentTerm",
                table: "TbPaymentTerm",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_PaymentTermId",
                table: "TbPurchaseInvoices",
                column: "PaymentTermId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbPurchaseInvoices_TbPaymentTerm_PaymentTermId",
                table: "TbPurchaseInvoices",
                column: "PaymentTermId",
                principalTable: "TbPaymentTerm",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
