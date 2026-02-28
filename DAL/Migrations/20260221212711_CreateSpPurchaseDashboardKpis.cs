using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpPurchaseDashboardKpis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SpPurchaseDashboardKpis
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @SupplierId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    -- Default: Current Month
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH InvoiceSummary AS
    (
        SELECT 
            SUM(NetTotal) AS TotalPurchases,
            COUNT(*) AS TotalInvoices
        FROM TbPurchaseInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc < @EndDateUtc
          AND Status = 2  -- Approved
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
    ),
    ReturnSummary AS
    (
        SELECT 
            SUM(NetTotal) AS TotalReturns
        FROM TbPurchaseReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc < @EndDateUtc
          AND Status = 2  -- Approved
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
    )
    SELECT
        ISNULL(I.TotalPurchases, 0) AS TotalPurchases,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(I.TotalPurchases, 0) - ISNULL(R.TotalReturns, 0) AS NetPurchases,
        ISNULL(I.TotalInvoices, 0) AS TotalInvoices
    FROM InvoiceSummary I
    CROSS JOIN ReturnSummary R;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE SpPurchaseDashboardKpis");
        }
    }
}
