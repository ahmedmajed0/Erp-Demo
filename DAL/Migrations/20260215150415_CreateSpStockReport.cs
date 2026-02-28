using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpStockReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SpStockReport]
    @OrganizationId UNIQUEIDENTIFIER,
    @ProductName NVARCHAR(255) = NULL,
    @Barcode NVARCHAR(255) = NULL,
    @LowStockOnly BIT = 0,
    @PageNumber INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 10;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        p.Id AS ProductId,
        p.Title AS ProductName,
        p.BarCode,
        p.Description,
        p.SalesPrice,
        p.PurchasePrice,
        p.ReorderPoint,
        p.OrganizationId,
        p.UnitId,
        u.TitleAr AS UnitTitleAr,
        u.TitleEn AS UnitTitleEn,
        p.CategoryId,
        c.TitleAr AS CategoryTitleAr,
        c.TitleEn AS CategoryTitleEn,
        ISNULL(inv.TotalAvailableQuantity, 0) AS TotalAvailableQuantity,
        CASE 
            WHEN ISNULL(inv.TotalAvailableQuantity, 0) <= p.ReorderPoint THEN 1
            ELSE 0
        END AS IsLowStock,
        COUNT(*) OVER() AS TotalCount
    FROM dbo.TbProducts p
    INNER JOIN dbo.TbUnits u ON p.UnitId = u.Id
    INNER JOIN dbo.TbCategories c ON p.CategoryId = c.Id
    LEFT JOIN (
        SELECT 
            ProductId,
            SUM(AvailableQuantity) AS TotalAvailableQuantity
        FROM dbo.TbInventories
        WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
        GROUP BY ProductId
    ) inv ON p.Id = inv.ProductId
    WHERE 
        p.OrganizationId = @OrganizationId
        AND p.IsDeleted = 0
        AND p.ProductType = 1
        AND (@ProductName IS NULL OR p.Title LIKE N'%' + @ProductName + N'%')
        AND (@Barcode IS NULL OR p.BarCode LIKE N'%' + @Barcode + N'%')
        AND (@LowStockOnly = 0 OR ISNULL(inv.TotalAvailableQuantity, 0) <= p.ReorderPoint)
    ORDER BY 
        CASE WHEN @LowStockOnly = 1 
             THEN (p.ReorderPoint - ISNULL(inv.TotalAvailableQuantity, 0)) 
        END DESC,
        p.CreatedDateUtc DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS SpStockReport;");
        }
    }
}
