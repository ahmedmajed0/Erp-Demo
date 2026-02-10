using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AllProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            //SpGetCustomerFinancialSummary
            migrationBuilder.Sql(@"CREATE OR ALTER   PROCEDURE [dbo].[SpGetCustomerFinancialSummary]
            @OrganizationId UNIQUEIDENTIFIER,
            @CustomerId UNIQUEIDENTIFIER
            AS
            BEGIN
                SET NOCOUNT ON;
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

                DECLARE 
                    @TotalInvoicesAmount      DECIMAL(18,2),
                    @InvoicesCount            INT,
                    @TotalOutstandingAmount   DECIMAL(18,2),
                    @TotalOverdueAmount       DECIMAL(18,2);

                /* ===============================
                   Invoices Aggregates (ONE SCAN)
                   =============================== */
                SELECT
                    @TotalInvoicesAmount = ISNULL(SUM(NetTotal), 0),
                    @InvoicesCount       = COUNT(*),
                    @TotalOutstandingAmount = ISNULL(SUM(RemainingAmountToPay), 0),
                    @TotalOverdueAmount = ISNULL(
                        SUM(
                            CASE 
                                WHEN DueDate < CAST(GETDATE() AS DATE)
                                     AND RemainingAmountToPay > 0
                                THEN RemainingAmountToPay
                                ELSE 0
                            END
                        ),
                    0)
                FROM TbSalesInvoices
                WHERE OrganizationId = @OrganizationId
                  AND CustomerId = @CustomerId
                  AND IsDeleted = 0
                  AND Status = 2; -- Approved

                /* ===============================
                   Result
                   =============================== */
                SELECT
                    @TotalInvoicesAmount    AS TotalInvoicesAmount,
                    @InvoicesCount          AS InvoicesCount,
                    @TotalOutstandingAmount AS TotalOutstandingAmount,
                    @TotalOverdueAmount     AS TotalOverdueAmount;
            END;");


            //SpGetInventoryTransactions
            migrationBuilder.Sql(@"CREATE OR ALTER   PROCEDURE [dbo].[SpGetInventoryTransactions]
                @IsDeleted BIT = 0,
                @Barcode NVARCHAR(255) = NULL,
                @CreatedByEmail NVARCHAR(255) = NULL,
                @WarehouseId UNIQUEIDENTIFIER = NULL,
                @CategoryId UNIQUEIDENTIFIER = NULL,
                @ProductId UNIQUEIDENTIFIER = NULL,
                @StartDate DATETIME2 = NULL,
                @EndDate DATETIME2 = NULL,
                @PageNumber INT = 1,
                @PageSize INT = 10
            AS
            BEGIN
                SET NOCOUNT ON;

                -- Calculate pagination offset
                DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

                -- Main query with filtering and pagination using OFFSET/FETCH
                SELECT 
                    w.Id AS WarehouseId,
                    w.NameAr AS WarehouseNameAr,
                    w.NameEn AS WarehouseNameEn,
                    it.Id AS InventoryTransactionId,
                    it.Type,
					it.RunningBalance,
					it.ReferenceCode,
                    it.Quantity,
                    it.CostPerUnit,
                    it.IsDeleted,
                    p.Id AS ProductId,
                    p.BarCode,
                    p.PurchasePrice,
                    p.SalesPrice,
                    it.CreatedDateUtc,
                    u.Email AS CreatedByEmail,
                    w.OrganizationId,
                    it.CreatedBy AS CreatedById,
                    p.UnitId,
                    p.CategoryId,
                    p.Title as ProductTitle,
                    COUNT(*) OVER() AS TotalCount
                FROM dbo.TbWarehouses w
                INNER JOIN dbo.TbInventoryTransactions it ON w.Id = it.WarehouseId
                INNER JOIN dbo.TbProducts p ON it.ProductId = p.Id
                INNER JOIN dbo.AspNetUsers u ON u.Id = it.CreatedBy
                WHERE 
                    -- Base filter for deleted status
                    it.IsDeleted = @IsDeleted
                    -- Barcode filter
                    AND (
                        @Barcode IS NULL 
                        OR @Barcode = ''
                        OR p.BarCode LIKE N'%' + @Barcode + N'%'
                    )
                    -- Created by email filter
                    AND (
                        @CreatedByEmail IS NULL 
                        OR @CreatedByEmail = ''
                        OR u.Email LIKE N'%' + @CreatedByEmail + N'%'
                    )
                    -- Warehouse filter
                    AND (
                        @WarehouseId IS NULL 
                        OR w.Id = @WarehouseId
                    )
                    -- Category filter
                    AND (
                        @CategoryId IS NULL 
                        OR p.CategoryId = @CategoryId
                    )
                    -- Product filter
                    AND (
                        @ProductId IS NULL 
                        OR p.Id = @ProductId
                    )
                    -- Date range filter
                    AND (
                        (@StartDate IS NULL OR it.CreatedDateUtc  >= @StartDate )
                        AND (@EndDate IS NULL OR it.CreatedDateUtc  <= @EndDate )
                    )
                ORDER BY it.CreatedDateUtc DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            END");

            //SpSupplierFinancialSummary
            migrationBuilder.Sql(@"CREATE OR ALTER   PROCEDURE [dbo].[SpSupplierFinancialSummary]
            @OrganizationId UNIQUEIDENTIFIER,
            @SupplierId UNIQUEIDENTIFIER
            AS
            BEGIN
                SET NOCOUNT ON;
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

                DECLARE 
                    @TotalInvoicesAmount      DECIMAL(18,2),
                    @InvoicesCount            INT,
                    @TotalOutstandingAmount   DECIMAL(18,2),
                    @TotalOverdueAmount       DECIMAL(18,2);

                /* ===============================
                   Purchase Invoices Aggregates (ONE SCAN)
                   =============================== */
                SELECT
                    @TotalInvoicesAmount = ISNULL(SUM(NetTotal), 0),
                    @InvoicesCount       = COUNT(*),
                    @TotalOutstandingAmount = ISNULL(SUM(RemainingAmountToPay), 0),
                    @TotalOverdueAmount = ISNULL(
                        SUM(
                            CASE 
                                WHEN DueDate < CAST(GETDATE() AS DATE)
                                     AND RemainingAmountToPay > 0
                                THEN RemainingAmountToPay
                                ELSE 0
                            END
                        ),
                    0)
                FROM TbPurchaseInvoices
                WHERE OrganizationId = @OrganizationId
                  AND SupplierId = @SupplierId
                  AND IsDeleted = 0
                  AND Status = 2; -- Approved

                /* ===============================
                   Result
                   =============================== */
                SELECT
                    @TotalInvoicesAmount    AS TotalInvoicesAmount,
                    @InvoicesCount          AS InvoicesCount,
                    @TotalOutstandingAmount AS TotalOutstandingAmount,
                    @TotalOverdueAmount     AS TotalOverdueAmount;
            END;");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[SpGetCustomerFinancialSummary];");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[SpGetInventoryTransactions];");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[SpSupplierFinancialSummary];");
        }
    }
}
