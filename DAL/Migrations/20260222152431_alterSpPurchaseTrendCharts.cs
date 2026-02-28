using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterSpPurchaseTrendCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   PROCEDURE [dbo].[SpPurchaseTrendCharts]
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @GroupBy        INT = 1,  -- 1=Daily, 2=Weekly, 3=Monthly, 4=Quarterly, 5=Yearly
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @SupplierId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    -- Validate GroupBy
    IF @GroupBy NOT IN (1,2,3,4,5)
        SET @GroupBy = 1; -- default daily

    -- Default: الشهر الحالي
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH PurchaseData AS (
        SELECT 
            CASE @GroupBy
                WHEN 1 THEN CAST(IssueDateUtc AS DATE)                                 -- Daily
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, IssueDateUtc), 0)         -- Weekly
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, IssueDateUtc), 0)       -- Monthly
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, IssueDateUtc), 0)   -- Quarterly
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, IssueDateUtc), 0)         -- Yearly
            END AS DateKey,
            SUM(NetTotal) AS TotalPurchases,
            COUNT(*) AS InvoiceCount  
        FROM TbPurchaseInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
        GROUP BY 
            CASE @GroupBy
                WHEN 1 THEN CAST(IssueDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, IssueDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, IssueDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, IssueDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, IssueDateUtc), 0)
            END
    ),
    ReturnsData AS (
        SELECT 
            CASE @GroupBy
                WHEN 1 THEN CAST(ReturnDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, ReturnDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, ReturnDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, ReturnDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, ReturnDateUtc), 0)
            END AS DateKey,
            SUM(NetTotal) AS TotalReturns,
            COUNT(*) AS ReturnCount 
        FROM TbPurchaseReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
        GROUP BY 
            CASE @GroupBy
                WHEN 1 THEN CAST(ReturnDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, ReturnDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, ReturnDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, ReturnDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, ReturnDateUtc), 0)
            END
    )
    SELECT 
        COALESCE(P.DateKey, R.DateKey) AS DateKey,
        ISNULL(P.TotalPurchases, 0) AS TotalPurchases,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(P.TotalPurchases, 0) - ISNULL(R.TotalReturns, 0) AS NetPurchases,
        ISNULL(P.InvoiceCount, 0) AS InvoiceCount  ,
        ISNULL(R.ReturnCount, 0)  AS ReturnCount
    FROM PurchaseData P
    FULL OUTER JOIN ReturnsData R ON P.DateKey = R.DateKey
    ORDER BY DateKey;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   PROCEDURE [dbo].[SpPurchaseTrendCharts]
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @GroupBy        INT = 1,  -- 1=Daily, 2=Weekly, 3=Monthly, 4=Quarterly, 5=Yearly
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @SupplierId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    -- Validate GroupBy
    IF @GroupBy NOT IN (1,2,3,4,5)
        SET @GroupBy = 1; -- default daily

    -- Default: الشهر الحالي
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH PurchaseData AS (
        SELECT 
            CASE @GroupBy
                WHEN 1 THEN CAST(IssueDateUtc AS DATE)                                 -- Daily
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, IssueDateUtc), 0)         -- Weekly
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, IssueDateUtc), 0)       -- Monthly
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, IssueDateUtc), 0)   -- Quarterly
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, IssueDateUtc), 0)         -- Yearly
            END AS DateKey,
            SUM(NetTotal) AS TotalPurchases,
            COUNT(*) AS InvoiceCount  
        FROM TbPurchaseInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
        GROUP BY 
            CASE @GroupBy
                WHEN 1 THEN CAST(IssueDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, IssueDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, IssueDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, IssueDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, IssueDateUtc), 0)
            END
    ),
    ReturnsData AS (
        SELECT 
            CASE @GroupBy
                WHEN 1 THEN CAST(ReturnDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, ReturnDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, ReturnDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, ReturnDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, ReturnDateUtc), 0)
            END AS DateKey,
            SUM(NetTotal) AS TotalReturns
        FROM TbPurchaseReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@SupplierId IS NULL OR SupplierId = @SupplierId)
        GROUP BY 
            CASE @GroupBy
                WHEN 1 THEN CAST(ReturnDateUtc AS DATE)
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, ReturnDateUtc), 0)
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, ReturnDateUtc), 0)
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, ReturnDateUtc), 0)
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, ReturnDateUtc), 0)
            END
    )
    SELECT 
        COALESCE(P.DateKey, R.DateKey) AS DateKey,
        ISNULL(P.TotalPurchases, 0) AS TotalPurchases,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(P.TotalPurchases, 0) - ISNULL(R.TotalReturns, 0) AS NetPurchases,
        ISNULL(P.InvoiceCount, 0) AS InvoiceCount  
    FROM PurchaseData P
    FULL OUTER JOIN ReturnsData R ON P.DateKey = R.DateKey
    ORDER BY DateKey;
END");
        }
    }
}
