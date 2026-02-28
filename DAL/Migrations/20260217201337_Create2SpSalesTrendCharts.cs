using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Create2SpSalesTrendCharts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SpSalesTrendCharts
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @GroupBy        INT = 1,
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @CustomerId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
	
	-- Validate GroupBy
	IF @GroupBy NOT IN (1,2,3,4,5)    --   1 =Daily  , 2 = Daily , 3 = Monthly, 4= Quarterly , 5 = Yearly
		SET @GroupBy = 1; -- default daily


    -- Default: الشهر الحالي
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH SalesData AS (
        SELECT 
            CASE @GroupBy
                WHEN 1 THEN CAST(IssueDateUtc AS DATE)                                 -- Daily
                WHEN 2 THEN DATEADD(WEEK, DATEDIFF(WEEK, 0, IssueDateUtc), 0)         -- Weekly
                WHEN 3 THEN DATEADD(MONTH, DATEDIFF(MONTH, 0, IssueDateUtc), 0)       -- Monthly
                WHEN 4 THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, IssueDateUtc), 0)   -- Quarterly
                WHEN 5 THEN DATEADD(YEAR, DATEDIFF(YEAR, 0, IssueDateUtc), 0)         -- Yearly
            END AS DateKey,
            SUM(NetTotal) AS TotalSales
        FROM TbSalesInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@CustomerId IS NULL OR CustomerId = @CustomerId)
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
        FROM TbSalesReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@CustomerId IS NULL OR CustomerId = @CustomerId)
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
        COALESCE(S.DateKey, R.DateKey) AS DateKey,
        ISNULL(S.TotalSales, 0) AS TotalSales,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(S.TotalSales, 0) - ISNULL(R.TotalReturns, 0) AS NetSales
    FROM SalesData S
    FULL OUTER JOIN ReturnsData R ON S.DateKey = R.DateKey
    ORDER BY DateKey;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SpSalesTrendCharts");
        }
    }
}
