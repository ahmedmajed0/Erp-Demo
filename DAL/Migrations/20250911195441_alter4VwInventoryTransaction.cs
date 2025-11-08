using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alter4VwInventoryTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create Or Alter view VwInventoryTransactions as 
                SELECT
                dbo.TbWarehouses.Id as WarehouseId,
                dbo.TbWarehouses.NameAr as WarehouseNameAr,
                dbo.TbWarehouses.NameEn as WarehouseNameEn,
                dbo.TbInventoryTransactions.Id AS InventoryTransactionId,
                dbo.TbInventoryTransactions.Type,
                dbo.TbInventoryTransactions.Quantity, 
                dbo.TbInventoryTransactions.CostPerUnit,
                dbo.TbInventoryTransactions.CurrentState,
                dbo.TbProducts.Id AS ProductId,
                dbo.TbProducts.BarCode ,
                dbo.TbProducts.PurchasePrice ,
                dbo.TbInventoryTransactions.CreatedDateUtc,
                AspNetUsers.Email as CreatedByEmail,
                dbo.TbWarehouses.OrganizationId,
                dbo.TbInventoryTransactions.CreatedBy as CreatedById,
                dbo.TbProducts.UnitId,
                dbo.TbProducts.CategoryId,
                dbo.TbProducts.Title
                FROM     dbo.TbWarehouses INNER JOIN
                                  dbo.TbInventoryTransactions ON dbo.TbWarehouses.Id = dbo.TbInventoryTransactions.WarehouseId INNER JOIN
                  dbo.TbProducts ON dbo.TbInventoryTransactions.ProductId = dbo.TbProducts.Id Inner Join AspNetUsers
				  on AspNetUsers.Id = dbo.TbInventoryTransactions.CreatedBy;
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create Or Alter view VwInventoryTransactions as 
                SELECT
                dbo.TbWarehouses.Id as WarehouseId,
                dbo.TbWarehouses.NameAr as WarehouseNameAr,
                dbo.TbWarehouses.NameEn as WarehouseNameEn,
                dbo.TbInventoryTransactions.Id AS InventoryTransactionId,
                dbo.TbInventoryTransactions.Type,
                dbo.TbInventoryTransactions.Quantity, 
                dbo.TbInventoryTransactions.CostPerUnit,
                dbo.TbInventoryTransactions.CurrentState,
                dbo.TbProducts.Id AS ProductId,
                dbo.TbProducts.BarCode ,
                dbo.TbInventoryTransactions.CreatedDateUtc,
                AspNetUsers.Email as CreatedByEmail,
                dbo.TbWarehouses.OrganizationId,
                dbo.TbInventoryTransactions.CreatedBy as CreatedById,
                dbo.TbProducts.UnitId,
                dbo.TbProducts.CategoryId,
                dbo.TbProducts.Title
                FROM     dbo.TbWarehouses INNER JOIN
                                  dbo.TbInventoryTransactions ON dbo.TbWarehouses.Id = dbo.TbInventoryTransactions.WarehouseId INNER JOIN
                  dbo.TbProducts ON dbo.TbInventoryTransactions.ProductId = dbo.TbProducts.Id Inner Join AspNetUsers
				  on AspNetUsers.Id = dbo.TbInventoryTransactions.CreatedBy;
                ");
        }
    }
}
