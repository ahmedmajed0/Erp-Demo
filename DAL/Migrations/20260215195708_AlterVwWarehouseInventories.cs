using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwWarehouseInventories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwWarehouseInventories]
            as
            SELECT 
            dbo.TbWarehouses.Id AS WarehouseId,
            dbo.TbWarehouses.NameAr AS WarehousesNameAr,
            dbo.TbWarehouses.NameEn AS WarehousesNameEn,
            dbo.TbWarehouses.Address AS WarehousesAddress, 
            dbo.TbWarehouses.City AS WarehousesCity,
            dbo.TbWarehouses.OrganizationId,
            dbo.TbInventories.Id AS InventoryId,
            dbo.TbInventories.ProductId, 
            dbo.TbInventories.AvailableQuantity
            FROM     dbo.TbWarehouses INNER JOIN
                              dbo.TbInventories ON dbo.TbWarehouses.Id = dbo.TbInventories.WarehouseId 
				              where dbo.TbWarehouses.IsDeleted = 0;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwWarehouseInventories]
            as
            SELECT dbo.TbWarehouses.Id AS WarehouseId,
            dbo.TbWarehouses.NameAr AS WarehousesNameAr,
            dbo.TbWarehouses.NameEn AS WarehousesNameEn,
            dbo.TbWarehouses.Address AS WarehousesAddress, 
            dbo.TbWarehouses.City AS WarehousesCity,
            dbo.TbWarehouses.IsDeleted,
            dbo.TbWarehouses.OrganizationId,
            dbo.TbChartOfAccounts.Id AS AccountId,
            dbo.TbChartOfAccounts.NameAr AS AccountNameAr, 
            dbo.TbChartOfAccounts.NameEn AS AccountNameEn,
            dbo.TbChartOfAccounts.Code AS AccountCode,
            dbo.TbChartOfAccounts.AccountNature,
            dbo.TbInventories.Id AS InventoryId,
            dbo.TbInventories.ProductId, 
            dbo.TbInventories.AvailableQuantity,
            dbo.TbInventories.OpeningBalance
            FROM     dbo.TbWarehouses INNER JOIN
                  dbo.TbInventories ON dbo.TbWarehouses.Id = dbo.TbInventories.WarehouseId INNER JOIN
                  dbo.TbChartOfAccounts ON dbo.TbWarehouses.AccountId = dbo.TbChartOfAccounts.Id");
        }
    }
}
