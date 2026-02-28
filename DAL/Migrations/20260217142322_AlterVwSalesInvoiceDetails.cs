using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwSalesInvoiceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER       VIEW [dbo].[VwSalesInvoiceDetails] AS
                SELECT 
			    si.Id,
                si.OrganizationId,
			    si.WarehouseId,
			    w.NameAr as WarehouseNameAr,
			    w.NameEn as WarehouseNameEn,
                si.CustomerId,
			    si.CustomerName,
			    si.CustomerVATNumber,
                si.IssueDateUtc, 
                si.DueDateUtc,
			    si.SupplyDateUtc,
                si.ReferenceCode,
                si.Description,
                si.Notes,
                si.SubTotal,
                si.TotalTax, 
                si.NetTotal,
			    si.RemainingAmountToPay,
                si.IsDeleted,
                si.CreatedDateUtc,
                si.Status,
				si.PaymentStatus,
                si.TotalDiscount,
                cust.Phone as CustomerPhone,
                cust.Email as CustomerEmail,
                cust.ReferenceCode AS CustomerReferenceCode,
			     org.Name as OrganizationName,
			     org.District as OrganizationDistrict,
			     org.CommercialRegistrationNo,
			     org.VATNumber as OrganizationVATNumber, 
                 org.ImagePath as OrganizationImagePath
                FROM     dbo.TbSalesInvoices si INNER JOIN
                         dbo.TbCustomers cust ON si.CustomerId = cust.Id
					     INNER JOIN TbWarehouses w on si.WarehouseId = w.Id
					     INNER JOIN dbo.TbOrganizations org ON si.OrganizationId = org.Id
		                 where si.IsDeleted = 0 ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER       VIEW [dbo].[VwSalesInvoiceDetails] AS
                SELECT 
			    si.Id,
                si.OrganizationId,
			    si.WarehouseId,
			    w.NameAr as WarehouseNameAr,
			    w.NameEn as WarehouseNameEn,
                si.CustomerId,
			    si.CustomerName,
			    si.CustomerVATNumber,
                si.IssueDate, 
                si.DueDate,
			    si.SupplyDate,
                si.ReferenceCode,
                si.Description,
                si.Notes,
                si.SubTotal,
                si.TotalTax, 
                si.NetTotal,
			    si.RemainingAmountToPay,
                si.IsDeleted,
                si.CreatedDateUtc,
                si.Status,
				si.PaymentStatus,
                si.TotalDiscount,
                cust.Phone as CustomerPhone,
                cust.Email as CustomerEmail,
                cust.ReferenceCode AS CustomerReferenceCode,
			     org.Name as OrganizationName,
			     org.District as OrganizationDistrict,
			     org.CommercialRegistrationNo,
			     org.VATNumber as OrganizationVATNumber, 
                 org.ImagePath as OrganizationImagePath
                FROM     dbo.TbSalesInvoices si INNER JOIN
                         dbo.TbCustomers cust ON si.CustomerId = cust.Id
					     INNER JOIN TbWarehouses w on si.WarehouseId = w.Id
					     INNER JOIN dbo.TbOrganizations org ON si.OrganizationId = org.Id
		                 where si.IsDeleted = 0 ");
        }
    }
}
