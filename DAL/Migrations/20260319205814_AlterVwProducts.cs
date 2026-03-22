using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"   CREATE OR ALTER     view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
			p.OrganizationId,
            p.Title AS ProductName
            , p.BarCode,
            p.SalesPrice,
            p.ProductType,
            p.IsDeleted,
            p.UnitId,
            u.NameAr AS UnitNameAr,
            u.NameEn AS UnitNameEn
            FROM     dbo.TbProducts AS p  INNER JOIN
                              dbo.TbUnits AS u ON p.UnitId = u.Id ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"            CREATE OR ALTER     view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
            p.Title AS ProductName
            , p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.ProductType,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.NameAr AS UnitNameAr,
            u.NameEn AS UnitNameEn,
            p.CategoryId, 
            c.NameAr AS CategoryNameAr,
            c.NameEn AS CategoryNameEn,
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
            p.ProductType,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.NameAr,
            u.NameEn,
            p.CategoryId,
            c.NameAr,
            c.NameEn,
            p.OrganizationId,
            org.Name");
        }
    }
}
