using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpBalanceSheets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpBalanceSheets
(
    @OrganizationId UNIQUEIDENTIFIER,
    @AsOfDateUtc    DATETIME = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @AsOfDateUtc IS NULL
        SET @AsOfDateUtc = GETUTCDATE();

    SELECT
        c.Code,
        c.NameAr,
        c.NameEn,
        c.AccountType,
        c.AccountCategory,
        c.ParentId,
        c.IsPostingAccount,
        ISNULL(SUM(l.Debit - l.Credit), 0) AS Balance
    FROM TbChartOfAccounts c
    LEFT JOIN TbJournalEntryLines l ON l.AccountId = c.Id
        AND l.OrganizationId = @OrganizationId
        AND l.IsDeleted = 0
    LEFT JOIN TbJournalEntries j ON j.Id = l.JournalEntryId
        AND j.IsPosted = 1
        AND j.IsDeleted = 0
        AND j.EntryDateUtc < @AsOfDateUtc
    WHERE c.OrganizationId = @OrganizationId
      AND c.AccountStatus = 1
      AND c.AccountCategory IN (1, 2, 3)
    GROUP BY
        c.Id, c.Code, c.NameAr, c.NameEn,
        c.AccountType, c.AccountCategory,
        c.ParentId, c.IsPostingAccount
    HAVING ISNULL(SUM(l.Debit - l.Credit), 0) != 0
    ORDER BY c.Code;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
