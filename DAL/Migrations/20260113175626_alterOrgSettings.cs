using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterOrgSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_SalesAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.RenameColumn(
                name: "SalesAccountId",
                table: "TbOrganizationAccountingSettings",
                newName: "SalesRevenueAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationAccountingSettings_SalesAccountId",
                table: "TbOrganizationAccountingSettings",
                newName: "IX_TbOrganizationAccountingSettings_SalesRevenueAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_SalesRevenueAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "SalesRevenueAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_SalesRevenueAccountId",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.RenameColumn(
                name: "SalesRevenueAccountId",
                table: "TbOrganizationAccountingSettings",
                newName: "SalesAccountId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationAccountingSettings_SalesRevenueAccountId",
                table: "TbOrganizationAccountingSettings",
                newName: "IX_TbOrganizationAccountingSettings_SalesAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_SalesAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "SalesAccountId",
                principalTable: "TbChartOfAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
