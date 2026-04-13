using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSalesViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsedDate",
                table: "TbPurchaseReturnUsages",
                newName: "UsedDateUtc");

            migrationBuilder.Sql(@"CREATE OR ALTER         VIEW [dbo].[VwSalesInvoiceDetails] AS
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
					     INNER JOIN dbo.TbOrganizations org ON si.OrganizationId = org.Id");

            migrationBuilder.Sql(@"CREATE OR ALTER     view  [dbo].[VwSalesReturnDetails] as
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
					 INNER JOIN dbo.TbOrganizations org ON sr.OrganizationId = org.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UsedDateUtc",
                table: "TbPurchaseReturnUsages",
                newName: "UsedDate");
        }
    }
}
