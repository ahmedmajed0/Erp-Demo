using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateTbOrganizationAccountingSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbOrganizationAccountingSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CashAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    InventoryAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountsReceivableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountsPayableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SalesAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    COGSAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpensesAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AutoPostJournalEntries = table.Column<bool>(type: "bit", nullable: false),
                    AllowNegativeInventory = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbOrganizationAccountingSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_AccountsPayableId",
                        column: x => x.AccountsPayableId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_AccountsReceivableId",
                        column: x => x.AccountsReceivableId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_COGSAccountId",
                        column: x => x.COGSAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_CashAccountId",
                        column: x => x.CashAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_ExpensesAccountId",
                        column: x => x.ExpensesAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_InventoryAccountId",
                        column: x => x.InventoryAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbChartOfAccounts_SalesAccountId",
                        column: x => x.SalesAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbOrganizationAccountingSettings_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_AccountsPayableId",
                table: "TbOrganizationAccountingSettings",
                column: "AccountsPayableId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_AccountsReceivableId",
                table: "TbOrganizationAccountingSettings",
                column: "AccountsReceivableId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_BankAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_CashAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "CashAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_COGSAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "COGSAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_ExpensesAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "ExpensesAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_InventoryAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "InventoryAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_IsDeleted",
                table: "TbOrganizationAccountingSettings",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_OrganizationId",
                table: "TbOrganizationAccountingSettings",
                column: "OrganizationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_SalesAccountId",
                table: "TbOrganizationAccountingSettings",
                column: "SalesAccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbOrganizationAccountingSettings");
        }
    }
}
