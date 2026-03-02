using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpTrialBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpTrialBalances
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Now DATETIME = GETUTCDATE();

    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    SELECT
        c.Code,
        c.NameAr,
        c.NameEn,
        c.AccountCategory,
        c.AccountType,
        ISNULL(SUM(l.Debit), 0)  AS TotalDebit,
        ISNULL(SUM(l.Credit), 0) AS TotalCredit,
        ISNULL(SUM(l.Debit - l.Credit), 0) AS Balance
    FROM TbChartOfAccounts c
    LEFT JOIN TbJournalEntryLines l ON l.AccountId = c.Id
        AND l.OrganizationId = @OrganizationId
        AND l.IsDeleted = 0
    LEFT JOIN TbJournalEntries j ON j.Id = l.JournalEntryId
        AND j.IsPosted = 1
        AND j.IsDeleted = 0
        AND j.EntryDateUtc >= @StartDateUtc
        AND j.EntryDateUtc <  @EndDateUtc
    WHERE c.OrganizationId = @OrganizationId
      AND c.AccountStatus = 1
      AND c.IsPostingAccount = 1
    GROUP BY
        c.Id, c.Code, c.NameAr, c.NameEn,
        c.AccountCategory, c.AccountType
    HAVING ISNULL(SUM(l.Debit), 0) != 0
        OR ISNULL(SUM(l.Credit), 0) != 0
    ORDER BY c.Code;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
