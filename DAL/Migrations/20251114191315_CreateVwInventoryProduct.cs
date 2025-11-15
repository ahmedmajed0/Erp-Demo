using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwInventoryProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwInventoryProducts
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
                              dbo.TbProducts ON dbo.TbInventories.ProductId = dbo.TbProducts.Id
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW VwInventoryProducts");
        }
    }
}
