using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterOrgAccSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_BankAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationAccountingSettings_BankAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropColumn(
                name: "AllowNegativeCustomerBalance",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropColumn(
                name: "AllowNegativeSupplierBalance",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropColumn(
                name: "BankAccountId",
                table: "TbOrganizationAccountingSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowNegativeCustomerBalance",
                table: "TbOrganizationAccountingSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AllowNegativeSupplierBalance",
                table: "TbOrganizationAccountingSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "BankAccountId",
                table: "TbOrganizationAccountingSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_BankAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "BankAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_BankAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "BankAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
