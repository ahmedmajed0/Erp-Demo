using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addVwWarehouseInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwWarehouseInventories as 
                SELECT 
                dbo.TbWarehouses.Id as WarehouseId,
                dbo.TbWarehouses.NameAr as WarehousesNameAr,
                dbo.TbWarehouses.NameEn as WarehousesNameEn,
                dbo.TbWarehouses.Address as WarehousesAddress,
                dbo.TbWarehouses.City as WarehousesCity,
                dbo.TbWarehouses.CurrentState,
                dbo.TbWarehouses.OrganizationId, 
                dbo.TbChartOfAccounts.Id AS AccountId,
                dbo.TbChartOfAccounts.NameAr AS AccountNameAr,
                dbo.TbChartOfAccounts.NameEn AS AccountNameEn,
                dbo.TbChartOfAccounts.Code AccountCode,
                dbo.TbChartOfAccounts.AccountNature,
                dbo.TbInventories.Id AS InventoryId, 
                dbo.TbInventories.ProductId,
                dbo.TbInventories.AvailableQuantity,
                dbo.TbInventories.OpeningBalance
                                FROM     dbo.TbWarehouses INNER JOIN
                                                  dbo.TbInventories ON dbo.TbWarehouses.Id = dbo.TbInventories.WarehouseId INNER JOIN
                                                  dbo.TbChartOfAccounts ON dbo.TbWarehouses.AccountId = dbo.TbChartOfAccounts.Id

");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS VwWarehouseInventories");
        }
    }
}
