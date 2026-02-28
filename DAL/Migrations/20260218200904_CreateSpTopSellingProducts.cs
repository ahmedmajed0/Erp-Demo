using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpTopSellingProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SpTopSellingProducts
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @TopCount       INT = 5,
    @WarehouseId    UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    -- Default: Currnet Month
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH ProductSales AS
    (
        SELECT 
            IT.ProductId,
            IT.ProductName,
            SUM(IT.Quantity) AS TotalQuantitySold,
            SUM(IT.TotalPrice) AS TotalSales,  
            COUNT(DISTINCT IT.SalesInvoiceId) AS InvoiceCount
        FROM TbSalesInvoiceItems IT
        INNER JOIN TbSalesInvoices I ON IT.SalesInvoiceId = I.Id
        WHERE I.OrganizationId = @OrganizationId
          AND I.IssueDateUtc >= @StartDateUtc
          AND I.IssueDateUtc < @EndDateUtc
          AND I.Status = 2
          AND I.IsDeleted = 0
          AND (@WarehouseId IS NULL OR I.WarehouseId = @WarehouseId)
        GROUP BY IT.ProductId, IT.ProductName
    ),
    ProductReturns AS
    (
        SELECT 
            RI.ProductId,
            SUM(RI.ReturnedQuantity) AS TotalQuantityReturned,
            SUM(RI.TotalPrice) AS TotalReturns  
        FROM TbSalesReturnItems RI
        INNER JOIN TbSalesReturns R ON RI.SalesReturnId = R.Id
        WHERE R.OrganizationId = @OrganizationId
          AND R.ReturnDateUtc >= @StartDateUtc
          AND R.ReturnDateUtc < @EndDateUtc
          AND R.Status = 2
          AND R.IsDeleted = 0
          AND (@WarehouseId IS NULL OR R.WarehouseId = @WarehouseId)
        GROUP BY RI.ProductId
    )
    SELECT TOP(@TopCount)
        S.ProductId,
        S.ProductName,
        -- Sales
        S.TotalQuantitySold,
        S.TotalSales,
        -- Returns
        ISNULL(R.TotalQuantityReturned, 0) AS TotalQuantityReturned,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        -- الصافي
        S.TotalQuantitySold - ISNULL(R.TotalQuantityReturned, 0) AS NetQuantity,
        S.TotalSales - ISNULL(R.TotalReturns, 0) AS NetSales,
        -- النسب
        CASE 
            WHEN S.TotalQuantitySold > 0 
            THEN (ISNULL(R.TotalQuantityReturned, 0) * 100.0) / S.TotalQuantitySold 
            ELSE 0 
        END AS ReturnPercentage,
        -- Add
        S.InvoiceCount
    FROM ProductSales S
    LEFT JOIN ProductReturns R ON S.ProductId = R.ProductId
    ORDER BY NetSales DESC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE SpTopSellingProducts");
        }
    }
}
