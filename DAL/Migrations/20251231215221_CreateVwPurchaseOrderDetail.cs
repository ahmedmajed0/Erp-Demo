using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwPurchaseOrderDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"create view VwPurchaseOrderDetails as
            SELECT 
			po.Id,
            po.OrganizationId,
			po.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            po.SupplierId,
            po.IssueDate, 
            po.DueDate,
            po.ReferenceCode,
            po.Description,
            po.Notes,
            po.SubTotal,
            po.TotalTax, 
            po.NetTotal,
            po.IsDeleted,
            po.CreatedDateUtc,
            po.Status,
            po.TotalDiscount,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseOrders po INNER JOIN
                     dbo.TbSuppliers sup ON po.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on po.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON po.OrganizationId = org.Id
		             where po.IsDeleted = 0 
        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view VwPurchaseOrderDetails");
        }
    }
}
