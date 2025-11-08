using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alter2VwInventoryTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwInventoryTransactions 
as
SELECT
dbo.TbWarehouses.Id AS WarehouseId,
dbo.TbWarehouses.NameAr AS WarehouseNameAr,
dbo.TbWarehouses.NameEn AS WarehouseNameEn,
dbo.TbInventoryTransactions.Id AS InventoryTransactionId, 
dbo.TbInventoryTransactions.Type,
dbo.TbInventoryTransactions.Quantity,
dbo.TbInventoryTransactions.CostPerUnit,
dbo.TbInventoryTransactions.IsDeleted,
dbo.TbProducts.Id AS ProductId,
dbo.TbProducts.BarCode, 
dbo.TbProducts.PurchasePrice,
dbo.TbInventoryTransactions.CreatedDateUtc,
dbo.AspNetUsers.Email AS CreatedByEmail,
dbo.TbWarehouses.OrganizationId,
dbo.TbInventoryTransactions.CreatedBy AS CreatedById, 
dbo.TbProducts.UnitId,
dbo.TbProducts.CategoryId,
dbo.TbProducts.Title
FROM     dbo.TbWarehouses INNER JOIN
                  dbo.TbInventoryTransactions ON dbo.TbWarehouses.Id = dbo.TbInventoryTransactions.WarehouseId INNER JOIN
                  dbo.TbProducts ON dbo.TbInventoryTransactions.ProductId = dbo.TbProducts.Id INNER JOIN
                  dbo.AspNetUsers ON dbo.AspNetUsers.Id = dbo.TbInventoryTransactions.CreatedBy
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
