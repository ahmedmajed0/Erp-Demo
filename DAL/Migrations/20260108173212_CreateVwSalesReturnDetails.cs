using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwSalesReturnDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view  VwSalesReturnDetails as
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
		             where sr.IsDeleted = 0 
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwSalesReturnDetails");
        }
    }
}
