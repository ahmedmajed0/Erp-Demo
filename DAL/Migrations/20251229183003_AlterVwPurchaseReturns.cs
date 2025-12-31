using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwPurchaseReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwPurchaseReturns as
            SELECT 
                pr.Id,
                pr.OrganizationId,
                pr.OriginalInvoiceId,
                pr.SupplierId,
                pr.WarehouseId,
                pr.Status, 
                pr.ReturnDate,
                pr.ReferenceCode,
                pr.Reason,
                pr.SubTotal,
                pr.TotalTax, 
                pr.TotalDiscount,
                pr.NetTotal,
                pr.AvailableAmount, 
                pr.IsDeleted,
                sup.Name AS SupplierName
            FROM dbo.TbPurchaseReturns pr
            INNER JOIN dbo.TbSuppliers sup 
                ON pr.SupplierId = sup.Id 
            WHERE pr.IsDeleted = 0;
            ");
        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwPurchaseReturns as
            SELECT 
                pr.Id,
                pr.OrganizationId,
                pr.OriginalInvoiceId,
                pr.SupplierId,
                pr.WarehouseId,
                pr.ReturnType, 
                pr.Status, 
                pr.ReturnDate,
                pr.ReferenceCode,
                pr.Reason,
                pr.SubTotal,
                pr.TotalTax, 
                pr.TotalDiscount,
                pr.NetTotal,
                pr.IsDeleted,
                sup.Name AS SupplierName
            FROM dbo.TbPurchaseReturns pr
            INNER JOIN dbo.TbSuppliers sup 
                ON pr.SupplierId = sup.Id 
            WHERE pr.IsDeleted = 0;
            ");
        }
    }
    
}
