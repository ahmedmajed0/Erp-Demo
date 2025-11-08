using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alter3SpGetInventoryTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER PROCEDURE [dbo].[SpGetInventoryTransactions]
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
                    COUNT(*) OVER() AS TotalRecords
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter PROCEDURE [dbo].[SpGetInventoryTransactions]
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
                    COUNT(*) OVER() AS TotalRecords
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
                        (@StartDate IS NULL OR CAST(it.CreatedDateUtc AS DATE) >= CAST(@StartDate AS DATE))
                        AND (@EndDate IS NULL OR CAST(it.CreatedDateUtc AS DATE) <= CAST(@EndDate AS DATE))
                    )
                ORDER BY it.CreatedDateUtc DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            END");
        }
    }
}
