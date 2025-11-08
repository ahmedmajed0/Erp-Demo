using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addVwProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create View VwProducts 
            as
            SELECT 
                p.Id AS ProductId,
                p.Title as ProductName,
                p.BarCode,
                p.Description,
                p.SalesPrice,
                p.PurchasePrice,
                p.ReorderPoint,
                p.IsService,
	            p.CurrentState,
	            p.CreatedDateUtc,
                p.UnitId,
                u.TitleAr as UnitTitleAr,
	            u.TitleEn as UnitTitleEn,
                p.CategoryId,
                c.TitleAr AS CategoryTitleAr,
	            c.TitleEn AS CategoryTitleEn,
                p.OrganizationId,
                org.Name AS OrganizationName,
                COALESCE(SUM(inv.AvailableQuantity), 0) AS TotalAvailableQuantity,
                COALESCE(SUM(inv.OpeningBalance), 0) AS TotalOpeningBalance,
                COUNT(inv.Id) AS NumberOfInventories
            FROM TbProducts p
            LEFT JOIN TbInventories inv ON p.Id = inv.ProductId
            LEFT JOIN TbUnits u ON p.UnitId = u.Id
            LEFT JOIN TbCategories c ON p.CategoryId = c.Id
            LEFT JOIN TbOrganizations org ON p.OrganizationId = org.Id
            where p.IsService = 0
            GROUP BY 
                p.Id,
                p.Title,
                p.BarCode,
                p.Description,
                p.SalesPrice,
                p.PurchasePrice,
                p.ReorderPoint,
                p.IsService,
                p.CurrentState,         
                p.CreatedDateUtc,        
                p.UnitId,
                u.TitleAr,
	            u.TitleEn,
                p.CategoryId,
                c.TitleAr,
	            c.TitleEn,
                p.OrganizationId,
                org.Name;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwProducts");
        }
    }
}
