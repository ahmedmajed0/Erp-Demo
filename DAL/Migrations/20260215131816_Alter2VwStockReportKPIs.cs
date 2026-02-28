using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter2VwStockReportKPIs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW [dbo].[VwStockReportKPIs]
AS
SELECT
    p.OrganizationId,

    -- ===== INVENTORY COUNTS =====
    COUNT(p.Id) AS TotalProducts,

    SUM(CASE 
        WHEN ISNULL(inv.TotalQty, 0) = 0 
        THEN 1 ELSE 0 
    END) AS ProductsOutOfStock,

    SUM(CASE 
        WHEN ISNULL(inv.TotalQty, 0) > 0 
             AND ISNULL(inv.TotalQty, 0) <= ISNULL(p.ReorderPoint, 0)
        THEN 1 ELSE 0 
    END) AS ProductsLowStock,

    -- ===== STOCK VALUATION =====
    SUM(ISNULL(inv.TotalQty, 0) * ISNULL(p.PurchasePrice, 0)) 
        AS StockAtPurchasePrice,

    SUM(ISNULL(inv.TotalQty, 0) * ISNULL(p.SalesPrice, 0)) 
        AS StockAtSalesPrice,

    SUM(ISNULL(inv.TotalQty, 0) *
        (ISNULL(p.SalesPrice, 0) - ISNULL(p.PurchasePrice, 0))
    ) AS StockGrossMargin,

    -- ===== REORDER ESTIMATION =====
    SUM(
        CASE 
            WHEN ISNULL(inv.TotalQty, 0) <= ISNULL(p.ReorderPoint, 0)
            THEN (ISNULL(p.ReorderPoint, 0) - ISNULL(inv.TotalQty, 0)) 
                 * ISNULL(p.PurchasePrice, 0)
            ELSE 0 
        END
    ) AS EstimatedReorderCost

FROM dbo.TbProducts AS p

LEFT JOIN (
    SELECT 
        OrganizationId,
        ProductId,
        SUM(AvailableQuantity) AS TotalQty
    FROM dbo.TbInventories
    WHERE IsDeleted = 0
    GROUP BY OrganizationId, ProductId
) AS inv
    ON p.Id = inv.ProductId
    AND p.OrganizationId = inv.OrganizationId

WHERE 
    p.IsDeleted = 0
    AND p.ProductType = 1 -- InventoryProduct فقط

GROUP BY 
    p.OrganizationId;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER   VIEW [dbo].[VwStockReportKPIs]
            AS
            SELECT
                p.OrganizationId,
    
                -- === INVENTORY COUNTS ===
                COUNT(DISTINCT p.Id) AS TotalProducts,
    
                COUNT(DISTINCT CASE 
                    WHEN ISNULL(inv.TotalQty, 0) = 0 
                    THEN p.Id 
                END) AS ProductsOutOfStock,
    
                COUNT(DISTINCT CASE 
                    WHEN ISNULL(inv.TotalQty, 0) > 0 
                    AND ISNULL(inv.TotalQty, 0) <= ISNULL(p.ReorderPoint, 0)
                    THEN p.Id 
                END) AS ProductsLowStock,
    
                -- === STOCK VALUATION ===
                ISNULL(SUM(inv.TotalQty * p.PurchasePrice), 0) AS StockAtPurchasePrice,
                ISNULL(SUM(inv.TotalQty * p.SalesPrice), 0) AS StockAtSalesPrice,
                ISNULL(SUM(inv.TotalQty * (p.SalesPrice - p.PurchasePrice)), 0) AS StockGrossMargin,
    
                -- === REORDER ===
                ISNULL(SUM(
                    CASE 
                        WHEN ISNULL(inv.TotalQty, 0) <= ISNULL(p.ReorderPoint, 0)
                        THEN (ISNULL(p.ReorderPoint, 0) - ISNULL(inv.TotalQty, 0)) * p.PurchasePrice
                        ELSE 0 
                    END
                ), 0) AS EstimatedReorderCost

            FROM dbo.TbProducts AS p

            LEFT JOIN (
                SELECT 
                    ProductId,
                    SUM(AvailableQuantity) AS TotalQty
                FROM dbo.TbInventories
                WHERE IsDeleted = 0
                GROUP BY ProductId
            ) AS inv ON p.Id = inv.ProductId

            WHERE p.IsDeleted = 0

            GROUP BY p.OrganizationId;");
        }
    }
}
