using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alter4SpProfitAndLossStatements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbJournalEntries_OrganizationId",
                table: "TbJournalEntries");

            migrationBuilder.AddColumn<bool>(
                name: "IsVATRegistered",
                table: "TbOrganizations",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_OrgId_Posted",
                table: "TbJournalEntries",
                columns: new[] { "OrganizationId", "IsPosted", "IsDeleted", "EntryDateUtc" });


            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SpProfitAndLossStatements]
(
    @OrganizationId   UNIQUEIDENTIFIER,
    @StartDateUtc     DATETIME = NULL,
    @EndDateUtc       DATETIME = NULL,
    @IgnoreDateFilter BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Now DATETIME = GETUTCDATE();

    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    -- جلب إعداد الضريبة
    DECLARE @IsVATRegistered BIT;
    SELECT @IsVATRegistered = COALESCE(IsVATRegistered, 0)
    FROM TbOrganizations
    WHERE Id = @OrganizationId;

    DECLARE @Revenue        DECIMAL(18,2) = 0;
    DECLARE @SalesReturns   DECIMAL(18,2) = 0;
    DECLARE @OtherIncome    DECIMAL(18,2) = 0;
    DECLARE @COGS           DECIMAL(18,2) = 0;
    DECLARE @Expenses       DECIMAL(18,2) = 0;
    DECLARE @Depreciation   DECIMAL(18,2) = 0;
    DECLARE @OtherExpense   DECIMAL(18,2) = 0;
    DECLARE @OutputTax      DECIMAL(18,2) = 0;
    DECLARE @InputTax       DECIMAL(18,2) = 0;

    SELECT
        @Revenue      = ISNULL(SUM(CASE WHEN c.AccountType = 13 THEN l.Credit - l.Debit ELSE 0 END), 0),
        @OtherIncome  = ISNULL(SUM(CASE WHEN c.AccountType = 14 THEN l.Credit - l.Debit ELSE 0 END), 0),
        @SalesReturns = ISNULL(SUM(CASE WHEN c.AccountType = 15 THEN l.Debit - l.Credit ELSE 0 END), 0),
        @Expenses     = ISNULL(SUM(CASE WHEN c.AccountType = 16 THEN l.Debit - l.Credit ELSE 0 END), 0),
        @Depreciation = ISNULL(SUM(CASE WHEN c.AccountType = 17 THEN l.Debit - l.Credit ELSE 0 END), 0),
        @COGS         = ISNULL(SUM(CASE WHEN c.AccountType = 18 THEN l.Debit - l.Credit ELSE 0 END), 0),
        @OtherExpense = ISNULL(SUM(CASE WHEN c.AccountType = 19 THEN l.Debit - l.Credit ELSE 0 END), 0),
        @OutputTax    = ISNULL(SUM(CASE WHEN c.AccountType = 21 THEN l.Credit - l.Debit ELSE 0 END), 0),
        @InputTax     = ISNULL(SUM(CASE WHEN c.AccountType = 22 THEN l.Debit - l.Credit ELSE 0 END), 0)

    FROM TbJournalEntryLines l
    INNER JOIN TbChartOfAccounts c ON l.AccountId = c.Id
    INNER JOIN TbJournalEntries j  ON l.JournalEntryId = j.Id
    WHERE l.OrganizationId = @OrganizationId
      AND (@IgnoreDateFilter = 1 OR (j.EntryDateUtc >= @StartDateUtc AND j.EntryDateUtc < @EndDateUtc))
      AND j.IsPosted = 1
      AND l.IsDeleted = 0
      AND j.IsDeleted = 0;

    -- حساب الضريبة بناءً على نوع النشاط
    DECLARE @NetTax DECIMAL(18,2) =
        CASE
            WHEN @IsVATRegistered = 1 THEN @OutputTax - @InputTax
            ELSE 0
        END;

    -- الـ InputTax تكلفة تشغيلية لو غير مسجل
    DECLARE @TotalOperatingExpenses DECIMAL(18,2) =
        CASE
            WHEN @IsVATRegistered = 1 THEN @Expenses + @Depreciation
            ELSE @Expenses + @Depreciation + @InputTax
        END;

    DECLARE @NetRevenue      DECIMAL(18,2) = @Revenue - @SalesReturns;
    DECLARE @GrossProfit     DECIMAL(18,2) = @NetRevenue - @COGS;
    DECLARE @OperatingProfit DECIMAL(18,2) = @GrossProfit - @TotalOperatingExpenses;
    DECLARE @ProfitBeforeTax DECIMAL(18,2) = @OperatingProfit + @OtherIncome - @OtherExpense;
    DECLARE @NetProfit       DECIMAL(18,2) = @ProfitBeforeTax - @NetTax;

    SELECT
        @Revenue                AS Revenue,
        @SalesReturns           AS SalesReturns,
        @NetRevenue             AS NetRevenue,
        @COGS                   AS CostOfRevenue,
        @GrossProfit            AS GrossProfit,
        @Expenses               AS OperatingExpenses,
        @Depreciation           AS Depreciation,
        @TotalOperatingExpenses AS TotalOperatingExpenses,
        @OperatingProfit        AS OperatingProfit,
        @OtherIncome            AS OtherIncome,
        @OtherExpense           AS OtherExpenses,
        @ProfitBeforeTax        AS ProfitBeforeTax,
        @NetTax                 AS TaxExpense,
        @NetProfit              AS NetProfit;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_OrgId_Posted",
                table: "TbJournalEntries");

            migrationBuilder.DropColumn(
                name: "IsVATRegistered",
                table: "TbOrganizations");

            migrationBuilder.CreateIndex(
                name: "IX_TbJournalEntries_OrganizationId",
                table: "TbJournalEntries",
                column: "OrganizationId");
        }
    }
}
