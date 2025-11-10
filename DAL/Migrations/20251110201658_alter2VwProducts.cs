using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alter2VwProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
            p.Title AS ProductName
            , p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.IsService,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr AS UnitTitleAr,
            u.TitleEn AS UnitTitleEn,
            p.CategoryId, 
            c.TitleAr AS CategoryTitleAr,
            c.TitleEn AS CategoryTitleEn,
            p.OrganizationId,
            org.Name AS OrganizationName,
            COALESCE (SUM(inv.AvailableQuantity), 0) AS TotalAvailableQuantity, COALESCE (SUM(inv.OpeningBalance), 0) 
                              AS TotalOpeningBalance, COUNT(inv.Id) AS NumberOfInventories
            FROM     dbo.TbProducts AS p LEFT OUTER JOIN
                              dbo.TbInventories AS inv ON p.Id = inv.ProductId LEFT OUTER JOIN
                              dbo.TbUnits AS u ON p.UnitId = u.Id LEFT OUTER JOIN
                              dbo.TbCategories AS c ON p.CategoryId = c.Id LEFT OUTER JOIN
                              dbo.TbOrganizations AS org ON p.OrganizationId = org.Id
            GROUP BY 
            p.Id,
            p.Title,
            p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.IsService,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr,
            u.TitleEn,
            p.CategoryId,
            c.TitleAr,
            c.TitleEn,
            p.OrganizationId,
            org.Name
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
            p.Title AS ProductName
            , p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.IsService,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr AS UnitTitleAr,
            u.TitleEn AS UnitTitleEn,
            p.CategoryId, 
            c.TitleAr AS CategoryTitleAr,
            c.TitleEn AS CategoryTitleEn,
            p.OrganizationId,
            org.Name AS OrganizationName,
            COALESCE (SUM(inv.AvailableQuantity), 0) AS TotalAvailableQuantity, COALESCE (SUM(inv.OpeningBalance), 0) 
                              AS TotalOpeningBalance, COUNT(inv.Id) AS NumberOfInventories
            FROM     dbo.TbProducts AS p LEFT OUTER JOIN
                              dbo.TbInventories AS inv ON p.Id = inv.ProductId LEFT OUTER JOIN
                              dbo.TbUnits AS u ON p.UnitId = u.Id LEFT OUTER JOIN
                              dbo.TbCategories AS c ON p.CategoryId = c.Id LEFT OUTER JOIN
                              dbo.TbOrganizations AS org ON p.OrganizationId = org.Id
            WHERE  (p.IsService = 0)
            GROUP BY 
            p.Id,
            p.Title,
            p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.IsService,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr,
            u.TitleEn,
            p.CategoryId,
            c.TitleAr,
            c.TitleEn,
            p.OrganizationId,
            org.Name
            ");
        }
    }
}
