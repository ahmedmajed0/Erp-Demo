using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter5VwPurchaseReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwPurchaseReturns as
            SELECT 
                pr.Id,
                pr.OrganizationId,
                pr.OriginalInvoiceId,
				pi.ReferenceCode as OriginalInvoiceRefCode,
				Pi.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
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
                pr.AvailableBalance, 
                pr.IsDeleted,
                sup.Name AS SupplierName
            FROM dbo.TbPurchaseReturns pr
            INNER JOIN dbo.TbSuppliers sup 
                ON pr.SupplierId = sup.Id 
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pr.OriginalInvoiceId = pi.Id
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
				pi.ReferenceCode as OriginalInvoiceRefCode,
				Pi.RemainingAmountToPay as InvoiceRemainingAmountToPay,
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
                pr.AvailableBalance, 
                pr.IsDeleted,
                sup.Name AS SupplierName
            FROM dbo.TbPurchaseReturns pr
            INNER JOIN dbo.TbSuppliers sup 
                ON pr.SupplierId = sup.Id 
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pr.OriginalInvoiceId = pi.Id
            WHERE pr.IsDeleted = 0;
            ");
        }
    }
}
