using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterVwInventoryProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwInventoryProducts]
            as
            SELECT
            dbo.TbInventories.Id as InventoryId,
            dbo.TbInventories.WarehouseId,
            dbo.TbInventories.AvailableQuantity,
            dbo.TbInventories.OpeningBalance,
            dbo.TbInventories.OrganizationId,
            dbo.TbInventories.IsDeleted,
            dbo.TbProducts.Id AS ProductId, 
            dbo.TbProducts.Title as ProductTitle,
            dbo.TbProducts.BarCode,
            dbo.TbProducts.SalesPrice,
            dbo.TbProducts.PurchasePrice,
            dbo.TbProducts.ReorderPoint,
            dbo.TbProducts.IsService,
            dbo.TbUnits.Id as UnitId,
            dbo.TbUnits.TitleAr as UnitTitleAr,
            dbo.TbUnits.TitleEn as UnitTitleEn
            FROM     dbo.TbInventories INNER JOIN
                              dbo.TbProducts ON dbo.TbInventories.ProductId = dbo.TbProducts.Id INNER JOIN
                              dbo.TbUnits ON dbo.TbProducts.UnitId = dbo.TbUnits.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwInventoryProducts]
            as
            SELECT
            dbo.TbInventories.Id as InventoryId,
            dbo.TbInventories.WarehouseId,
            dbo.TbInventories.AvailableQuantity,
            dbo.TbInventories.OpeningBalance,
            dbo.TbInventories.OrganizationId,
            dbo.TbInventories.IsDeleted,
            dbo.TbProducts.Id AS ProductId, 
            dbo.TbProducts.Title as ProductTitle,
            dbo.TbProducts.BarCode,
            dbo.TbProducts.SalesPrice,
            dbo.TbProducts.PurchasePrice,
            dbo.TbProducts.ReorderPoint,
            dbo.TbProducts.IsService
            FROM     dbo.TbInventories INNER JOIN
                              dbo.TbProducts ON dbo.TbInventories.ProductId = dbo.TbProducts.Id");
        }
    }
}
