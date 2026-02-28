using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSpSalesDashboardKpis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER PROCEDURE SpSalesDashboardKpis
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,    -- ✅ اختياري
    @EndDateUtc     DATETIME = NULL,    -- ✅ اختياري
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @CustomerId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    -- ✅ لو مفيش تواريخ → استخدم الشهر الحالي
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH InvoiceSummary AS
    (
        SELECT 
            SUM(NetTotal) AS TotalSales,
            SUM(CASE 
                    WHEN RemainingAmountToPay > 0 
                    THEN RemainingAmountToPay 
                    ELSE 0 
                END) AS OutstandingAmount,
            COUNT(*) AS TotalInvoices
        FROM TbSalesInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc <  @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@CustomerId  IS NULL OR CustomerId  = @CustomerId)
    ),
    ReturnSummary AS
    (
        SELECT 
            SUM(NetTotal) AS TotalReturns
        FROM TbSalesReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc <  @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
          AND (@CustomerId  IS NULL OR CustomerId  = @CustomerId)
    )
    SELECT
        @OrganizationId AS OrganizationId,
        ISNULL(I.TotalSales, 0) AS TotalSales,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(I.TotalSales, 0) - ISNULL(R.TotalReturns, 0) AS NetSales,
        ISNULL(I.OutstandingAmount, 0) AS OutstandingAmount,
        ISNULL(I.TotalInvoices, 0) AS TotalInvoices
    FROM InvoiceSummary I
    CROSS JOIN ReturnSummary R;
END
GO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SpSalesDashboardKpis
            (
                @OrganizationId UNIQUEIDENTIFIER,
                @StartDateUtc   DATETIME,
                @EndDateUtc     DATETIME,
                @WarehouseId    UNIQUEIDENTIFIER = NULL,
                @CustomerId     UNIQUEIDENTIFIER = NULL
            )
            AS
            BEGIN
                SET NOCOUNT ON;

                ;WITH InvoiceSummary AS
                (
                    SELECT 
                        SUM(NetTotal) AS TotalSales,
                        SUM(CASE 
                                WHEN RemainingAmountToPay > 0 
                                THEN RemainingAmountToPay 
                                ELSE 0 
                            END) AS OutstandingAmount,
                        COUNT(*) AS TotalInvoices
                    FROM TbSalesInvoices
                    WHERE OrganizationId = @OrganizationId
                      AND IssueDateUtc >= @StartDateUtc
                      AND IssueDateUtc <  @EndDateUtc
                      AND Status = 2              -- Approved فقط
                      AND IsDeleted = 0
                      AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
                      AND (@CustomerId  IS NULL OR CustomerId  = @CustomerId)
                ),
                ReturnSummary AS
                (
                    SELECT 
                        SUM(NetTotal) AS TotalReturns
                    FROM TbSalesReturns
                    WHERE OrganizationId = @OrganizationId
                      AND ReturnDateUtc >= @StartDateUtc
                      AND ReturnDateUtc <  @EndDateUtc
                      AND Status = 2              -- Approved فقط
                      AND IsDeleted = 0
                      AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
                      AND (@CustomerId  IS NULL OR CustomerId  = @CustomerId)
                )

                SELECT
		            @OrganizationId AS OrganizationId,
                    ISNULL(I.TotalSales, 0) AS TotalSales,
                    ISNULL(R.TotalReturns, 0) AS TotalReturns,
                    ISNULL(I.TotalSales, 0) - ISNULL(R.TotalReturns, 0) AS NetSales,
                    ISNULL(I.OutstandingAmount, 0) AS OutstandingAmount,
                    ISNULL(I.TotalInvoices, 0) AS TotalInvoices
                FROM InvoiceSummary I
                CROSS JOIN ReturnSummary R;

            END");
        }
    }
}
