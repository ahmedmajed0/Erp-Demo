using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addVatAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OutputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_InputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "InputVATAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_OutputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "OutputVATAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_InputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "InputVATAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_OutputVATAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "OutputVATAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_InputVATAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_OutputVATAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationAccountingSettings_InputVATAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationAccountingSettings_OutputVATAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropColumn(
                name: "InputVATAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropColumn(
                name: "OutputVATAccountId",
                table: "TbOrganizationAccountingSettings");
        }
    }
}
