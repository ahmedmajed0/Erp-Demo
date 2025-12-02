using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwInventoryCountDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"create view VwInventoryCountDetails as 
            SELECT 
            icd.Id,
            icd.ProductId,
            icd.InventoryCountId,
            icd.SystemQty,
            icd.ActualQty, 
            icd.UnitCost,
            icd.TotalValue,
            icd.Notes,
            icd.IsDeleted,
            p.Title as ProductTitle,
            p.BarCode as ProductBarCode,
            u.Id AS UnitId, 
            u.TitleAr as UnitTitleAr,
            u.TitleEn as UnitTitleEn
            FROM     dbo.TbInventoryCountDetails icd INNER JOIN
                              dbo.TbProducts p ON icd.ProductId = p.Id INNER JOIN
                              dbo.TbUnits u ON p.UnitId = u.Id
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwInventoryCountDetails");
        }
    }
}
