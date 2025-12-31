using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter4VwPurchaseInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwPurchaseInvoices] as
            SELECT 
			pi.Id as PurchaseInvoiceId,
            pi.OrganizationId,
            pi.PaymentTermId,
			pi.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pi.SupplierId,
            pi.Type,
            pi.IssueDate, 
            pi.DueDate,
			pi.SupplyDate,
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
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pi.WarehouseId = w.Id  INNER JOIN
                  dbo.TbOrganizations org ON pi.OrganizationId = org.Id AND sup.OrganizationId = org.Id AND w.OrganizationId = org.Id
		             where Type = 2 -- PurchaseInvoice
        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwPurchaseInvoices] as
            SELECT 
			pi.Id as PurchaseOrderId,
            pi.OrganizationId,
            pi.PaymentTermId,
			pi.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pi.SupplierId,
            pi.Type,
            pi.IssueDate, 
            pi.DueDate,
			pi.SupplyDate,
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
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pi.WarehouseId = w.Id  INNER JOIN
                  dbo.TbOrganizations org ON pi.OrganizationId = org.Id AND sup.OrganizationId = org.Id AND w.OrganizationId = org.Id
		             where Type = 2 -- PurchaseInvoice
        ");
        }
    }
}
