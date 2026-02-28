using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSalesReturnsViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   VIEW [dbo].[VwSalesReturns] AS
            SELECT 
                sr.Id,
                sr.OrganizationId,
                sr.OriginalInvoiceId,
				si.ReferenceCode as OriginalInvoiceRefCode,
				si.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
                sr.CustomerId,
                sr.WarehouseId,
                sr.Status, 
                sr.ReturnDateUtc,
                sr.ReferenceCode,
                sr.Reason,
                sr.SubTotal,
                sr.TotalTax, 
                sr.TotalDiscount,
                sr.NetTotal,
                sr.AvailableBalance, 
                sr.IsDeleted,
                sr.CustomerName,
				sr.CustomerVATNumber
            FROM dbo.TbSalesReturns sr
			INNER JOIN dbo.TbSalesInvoices si
				ON sr.OriginalInvoiceId = si.Id
            WHERE sr.IsDeleted = 0;");

            migrationBuilder.Sql(@"CREATE OR ALTER   view  [dbo].[VwSalesReturnDetails] as
            SELECT 
			sr.Id,
            sr.OrganizationId,
			sr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            sr.CustomerId,
            sr.ReferenceCode,
			sr.ReturnDateUtc,
            sr.Notes,
			sr.Reason,
            sr.SubTotal,
            sr.TotalTax, 
            sr.NetTotal,
			sr.AvailableBalance,
            sr.IsDeleted,
            sr.CreatedDateUtc,
            sr.Status,
            sr.TotalDiscount,
			sr.CustomerName,
			sr.CustomerVATNumber,
            cust.Phone as CustomerPhone,
            cust.Email as CustomerEmail,
            cust.ReferenceCode AS CustomerReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbSalesReturns sr INNER JOIN
                     dbo.TbCustomers cust ON sr.CustomerId = cust.Id
					 INNER JOIN TbWarehouses w on sr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON sr.OrganizationId = org.Id
		             where sr.IsDeleted = 0 ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   VIEW [dbo].[VwSalesReturns] AS
            SELECT 
                sr.Id,
                sr.OrganizationId,
                sr.OriginalInvoiceId,
				si.ReferenceCode as OriginalInvoiceRefCode,
				si.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
                sr.CustomerId,
                sr.WarehouseId,
                sr.Status, 
                sr.ReturnDate,
                sr.ReferenceCode,
                sr.Reason,
                sr.SubTotal,
                sr.TotalTax, 
                sr.TotalDiscount,
                sr.NetTotal,
                sr.AvailableBalance, 
                sr.IsDeleted,
                sr.CustomerName,
				sr.CustomerVATNumber
            FROM dbo.TbSalesReturns sr
			INNER JOIN dbo.TbSalesInvoices si
				ON sr.OriginalInvoiceId = si.Id
            WHERE sr.IsDeleted = 0;");


            migrationBuilder.Sql(@"CREATE OR ALTER   view  [dbo].[VwSalesReturnDetails] as
            SELECT 
			sr.Id,
            sr.OrganizationId,
			sr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            sr.CustomerId,
            sr.ReferenceCode,
			sr.ReturnDate,
            sr.Notes,
			sr.Reason,
            sr.SubTotal,
            sr.TotalTax, 
            sr.NetTotal,
			sr.AvailableBalance,
            sr.IsDeleted,
            sr.CreatedDateUtc,
            sr.Status,
            sr.TotalDiscount,
			sr.CustomerName,
			sr.CustomerVATNumber,
            cust.Phone as CustomerPhone,
            cust.Email as CustomerEmail,
            cust.ReferenceCode AS CustomerReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbSalesReturns sr INNER JOIN
                     dbo.TbCustomers cust ON sr.CustomerId = cust.Id
					 INNER JOIN TbWarehouses w on sr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON sr.OrganizationId = org.Id
		             where sr.IsDeleted = 0 ");
        }
    }
}
