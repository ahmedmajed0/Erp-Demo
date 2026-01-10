using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwSalesQuoteDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW VwSalesQuoteDetails AS
            SELECT 
			sq.Id,
            sq.OrganizationId,
			sq.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            sq.CustomerId,
			sq.CustomerName,
			sq.CustomerVATNumber,
            sq.IssueDate, 
            sq.DueDate,
            sq.ReferenceCode,
            sq.Description,
            sq.Notes,
            sq.SubTotal,
            sq.TotalTax, 
            sq.NetTotal,
            sq.IsDeleted,
            sq.CreatedDateUtc,
            sq.Status,
            sq.TotalDiscount,
            cust.Phone as CustomerPhone,
            cust.Email as CustomerEmail,
            cust.ReferenceCode AS CustomerReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbSalesQuotes sq INNER JOIN
                     dbo.TbCustomers cust ON sq.CustomerId = cust.Id
					 INNER JOIN TbWarehouses w on sq.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON sq.OrganizationId = org.Id
		             where sq.IsDeleted = 0 
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS VwSalesQuoteDetails");
        }
    }
}
