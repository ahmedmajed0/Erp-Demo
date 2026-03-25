using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwPurchaseInvoiceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   View [dbo].[VwPurchaseInvoiceDetails] as
            SELECT 
			pi.Id,
            pi.OrganizationId,
			pi.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pi.SupplierId,
            pi.IssueDateUtc, 
            pi.DueDateUtc,
			pi.SupplyDateUtc,
            pi.ReferenceCode,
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
            sup.ReferenceCode AS SupplierReferenceCode,
			sup.VATNumber AS SupplierVATNumber,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pi.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON pi.OrganizationId = org.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
