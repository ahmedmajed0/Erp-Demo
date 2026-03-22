using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwProducts2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"   CREATE OR ALTER       view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
			p.OrganizationId,
            p.Title AS ProductName
            , p.BarCode,
            p.SalesPrice,
			p.PurchasePrice,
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

        }
    }
}
