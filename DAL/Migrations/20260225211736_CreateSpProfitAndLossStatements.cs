using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpProfitAndLossStatements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpProfitAndLossStatements
(
    @OrganizationId   UNIQUEIDENTIFIER,
    @StartDate        DATETIME = NULL,
    @EndDate          DATETIME = NULL,
    @IgnoreDateFilter BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Now DATETIME = GETUTCDATE();

    -- Default: الشهر الحالي
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);

    IF @EndDate IS NULL
        SET @EndDate = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    -- جمع القيم حسب AccountCategory
    DECLARE @Revenue        DECIMAL(18,2) = 0;
    DECLARE @COGS           DECIMAL(18,2) = 0;
    DECLARE @Expenses       DECIMAL(18,2) = 0;
    DECLARE @OtherIncome    DECIMAL(18,2) = 0;
    DECLARE @OtherExpense   DECIMAL(18,2) = 0;
    DECLARE @OutputTax      DECIMAL(18,2) = 0;

    -- تجميع القيم من القيود
    SELECT
        @Revenue      = SUM(CASE WHEN c.AccountCategory = 4  THEN l.Credit - l.Debit ELSE 0 END),
        @COGS         = SUM(CASE WHEN c.AccountCategory = 5  THEN l.Debit - l.Credit ELSE 0 END),
        @Expenses     = SUM(CASE WHEN c.AccountCategory = 6  THEN l.Debit - l.Credit ELSE 0 END),
        @OtherIncome  = SUM(CASE WHEN c.AccountCategory = 7  THEN l.Credit - l.Debit ELSE 0 END),
        @OtherExpense = SUM(CASE WHEN c.AccountCategory = 8  THEN l.Debit - l.Credit ELSE 0 END),
        @OutputTax    = SUM(CASE WHEN c.AccountCategory = 10 THEN l.Credit - l.Debit ELSE 0 END)
    FROM TbJournalEntryLines l
    INNER JOIN TbChartOfAccounts c ON l.AccountId = c.Id
    INNER JOIN TbJournalEntries j  ON l.JournalEntryId = j.Id
    WHERE l.OrganizationId = @OrganizationId
      AND (@IgnoreDateFilter = 1 OR (j.EntryDateUtc >= @StartDate AND j.EntryDateUtc < @EndDate))
      AND j.IsPosted = 1
      AND l.IsDeleted = 0
      AND j.IsDeleted = 0;

    -- حساب الأرباح
    DECLARE @GrossProfit       DECIMAL(18,2) = @Revenue - @COGS;
    DECLARE @OperatingProfit   DECIMAL(18,2) = @GrossProfit - @Expenses;
    DECLARE @ProfitBeforeTax   DECIMAL(18,2) = @OperatingProfit + @OtherIncome - @OtherExpense;
    DECLARE @NetProfit         DECIMAL(18,2) = @ProfitBeforeTax - @OutputTax;

    -- عرض النتائج
    SELECT
        @Revenue            AS Revenue,
        @COGS               AS CostOfRevenue,
        @GrossProfit        AS GrossProfit,
        @Expenses           AS OperatingExpenses,
        @OperatingProfit    AS OperatingProfit,
        @OtherIncome        AS OtherIncome,
        @OtherExpense       AS OtherExpenses,
        @ProfitBeforeTax    AS ProfitBeforeTax,
        @OutputTax          AS OutputTax,
        @NetProfit          AS NetProfit;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SpProfitAndLossStatements");
        }
    }
}
