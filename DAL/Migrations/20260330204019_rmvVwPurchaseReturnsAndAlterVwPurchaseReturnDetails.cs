using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class rmvVwPurchaseReturnsAndAlterVwPurchaseReturnDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS [dbo].[VwPurchaseReturns]");


            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwPurchaseReturnDetails] as
            SELECT 
			pr.Id,
            pr.OrganizationId,
			pr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pr.SupplierId,
            pr.ReferenceCode,
			pr.ReturnDateUtc,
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
			sup.VATNumber AS SupplierVATNumber,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseReturns pr INNER JOIN
                     dbo.TbSuppliers sup ON pr.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON pr.OrganizationId = org.Id ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
