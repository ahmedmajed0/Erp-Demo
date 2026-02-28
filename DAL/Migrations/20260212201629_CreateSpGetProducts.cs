using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpGetProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER PROCEDURE [dbo].[SpGetProducts]
                @OrganizationId UNIQUEIDENTIFIER,
                @IsDeleted BIT = 0,
                @ProductName NVARCHAR(255) = NULL,
                @Barcode NVARCHAR(255) = NULL,
                @CategoryId UNIQUEIDENTIFIER = NULL,
                @UnitId UNIQUEIDENTIFIER = NULL,
                @PageNumber INT = 1,
                @PageSize INT = 10
            AS
            BEGIN
                SET NOCOUNT ON;
    
                IF @PageNumber < 1 
                    SET @PageNumber = 1;
    
                IF @PageSize < 1 OR @PageSize > 100 
                    SET @PageSize = 10;
    
                DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
                SELECT 
                    p.Id AS ProductId,
                    p.Title AS ProductName,
                    p.BarCode,
                    p.Description,
                    p.SalesPrice,
                    p.PurchasePrice,
                    p.ReorderPoint,
                    p.ProductType,
                    p.IsDeleted,
                    p.CreatedDateUtc,
                    p.UnitId,
                    u.TitleAr AS UnitTitleAr,
                    u.TitleEn AS UnitTitleEn,
                    p.CategoryId,
                    c.TitleAr AS CategoryTitleAr,
                    c.TitleEn AS CategoryTitleEn,
                    p.OrganizationId,
                    ISNULL(inv.TotalAvailableQuantity, 0) AS TotalAvailableQuantity,
                    ISNULL(inv.NumberOfInventories, 0) AS NumberOfInventories,
                    COUNT(*) OVER() AS TotalCount
                FROM dbo.TbProducts p
                INNER JOIN dbo.TbUnits u ON p.UnitId = u.Id
                INNER JOIN dbo.TbCategories c ON p.CategoryId = c.Id
                LEFT JOIN (
                    SELECT 
                        ProductId,
                        OrganizationId,
                        SUM(AvailableQuantity) AS TotalAvailableQuantity,
                        COUNT(Id) AS NumberOfInventories
                    FROM dbo.TbInventories
                    WHERE OrganizationId = @OrganizationId
                    GROUP BY ProductId, OrganizationId
                ) inv 
                    ON p.Id = inv.ProductId
                    AND p.OrganizationId = inv.OrganizationId
                WHERE 
                    p.OrganizationId = @OrganizationId
                    AND p.IsDeleted = @IsDeleted
                    AND (@ProductName IS NULL OR @ProductName = '' OR p.Title LIKE N'%' + @ProductName + N'%')
                    AND (@Barcode IS NULL OR @Barcode = '' OR p.BarCode LIKE N'%' + @Barcode + N'%')
                    AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
                    AND (@UnitId IS NULL OR p.UnitId = @UnitId)
                ORDER BY p.CreatedDateUtc DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS [dbo].[SpGetProducts]");
        }
    }
}
