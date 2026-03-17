using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwPurchaseInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwPurchaseInvoices] as
            SELECT 
			pi.Id,
            pi.OrganizationId,
			pi.WarehouseId,
            pi.SupplierId,
            pi.IssueDateUtc, 
            pi.DueDateUtc,
			pi.SupplyDateUtc,
            pi.ReferenceCode,
            pi.Description,
            pi.Notes,
            pi.SubTotal,
            pi.TotalTax, 
            pi.NetTotal,
            pi.IsDeleted,
            pi.CreatedDateUtc,
            pi.Status,
            pi.TotalDiscount,
            pi.RemainingAmountToPay,
            pi.PaymentStatus,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
