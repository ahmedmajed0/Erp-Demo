using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwInventoryCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view  VwInventoryCounts as
            SELECT 
            ic.Id as InventoryCountId,
            ic.WarehouseId,
            ic.GainAccountId,
            ic.LossAccountId,
            ic.CountDateUtc,
            ic.Status, 
            ic.Notes,
            ic.IsDeleted,
            w.NameAr as WarehouseNameAr,
            w.NameEn as WarehouseNameEn,
            w.OrganizationId,
            gainAcc.Code as GainAccountCode,
            gainAcc.NameAr AS GainAccountNameAr, 
            gainAcc.NameEn AS GainAccountNameEn,
            lossAcc.Code as LossAccountCode,
            lossAcc.NameAr AS LossAccountNameAr, 
            lossAcc.NameEn AS LossAccountNameEn
            FROM     dbo.TbInventoryCounts ic INNER JOIN dbo.TbWarehouses w
            ON ic.WarehouseId = w.Id INNER JOIN dbo.TbChartOfAccounts gainAcc
            ON ic.GainAccountId = gainAcc.Id  INNER JOIN dbo.TbChartOfAccounts lossAcc
            on ic.LossAccountId = lossAcc.Id ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwInventoryCounts");
        }
    }
}
