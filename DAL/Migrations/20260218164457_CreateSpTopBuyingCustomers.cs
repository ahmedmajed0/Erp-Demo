using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpTopBuyingCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SpTopBuyingCustomers
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @TopN           INT = 10,
    @WarehouseId    UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME = GETUTCDATE();
    
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);
    
    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    ;WITH CustomerSales AS
    (
        SELECT 
            CustomerId,
            SUM(NetTotal) AS TotalSales,
            SUM(CASE WHEN RemainingAmountToPay > 0 
                     THEN RemainingAmountToPay 
                     ELSE 0 END) AS OutstandingAmount,
            COUNT(*) AS TotalInvoices
        FROM TbSalesInvoices
        WHERE OrganizationId = @OrganizationId
          AND IssueDateUtc >= @StartDateUtc
          AND IssueDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
        GROUP BY CustomerId
    ),
    CustomerReturns AS
    (
        SELECT 
            CustomerId,
            SUM(NetTotal) AS TotalReturns
        FROM TbSalesReturns
        WHERE OrganizationId = @OrganizationId
          AND ReturnDateUtc >= @StartDateUtc
          AND ReturnDateUtc < @EndDateUtc
          AND Status = 2
          AND IsDeleted = 0
          AND (@WarehouseId IS NULL OR WarehouseId = @WarehouseId)
        GROUP BY CustomerId
    )
    SELECT TOP(@TopN)
        C.Id AS CustomerId,
        C.Name AS CustomerName,
        ISNULL(S.TotalSales, 0) AS TotalSales,
        ISNULL(R.TotalReturns, 0) AS TotalReturns,
        ISNULL(S.TotalSales, 0) - ISNULL(R.TotalReturns, 0) AS NetSales,
        ISNULL(S.TotalInvoices, 0) AS TotalInvoices,
        ISNULL(S.OutstandingAmount, 0) AS OutstandingAmount,
        CASE 
            WHEN S.TotalInvoices > 0 
            THEN (ISNULL(S.TotalSales, 0) - ISNULL(R.TotalReturns, 0)) / S.TotalInvoices 
            ELSE 0 
        END AS AvgInvoiceValue
    FROM TbCustomer C
    INNER JOIN CustomerSales S ON C.Id = S.CustomerId
    LEFT JOIN CustomerReturns R ON C.Id = R.CustomerId
    WHERE C.IsDeleted = 0
    ORDER BY NetSales DESC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE SpTopBuyingCustomers");
        }
    }
}
