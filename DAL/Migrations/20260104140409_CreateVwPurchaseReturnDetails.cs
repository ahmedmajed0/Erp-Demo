using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwPurchaseReturnDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"create view VwPurchaseReturnDetails as
            SELECT 
			pr.Id,
            pr.OrganizationId,
			pr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pr.SupplierId,
            pr.ReferenceCode,
			pr.ReturnDate,
            pr.Notes,
			pr.Reason,
            pr.SubTotal,
            pr.TotalTax, 
            pr.NetTotal,
			pr.AvailableBalance,
            pr.IsDeleted,
            pr.CreatedDateUtc,
            pr.Status,
            pr.TotalDiscount,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseReturns pr INNER JOIN
                     dbo.TbSuppliers sup ON pr.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON pr.OrganizationId = org.Id
		             where pr.IsDeleted = 0 
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view VwPurchaseReturnDetails");
        }
    }
}
