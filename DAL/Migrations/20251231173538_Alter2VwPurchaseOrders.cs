using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter2VwPurchaseOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwPurchaseOrders] as
            SELECT
			po.Id as Id,
            po.OrganizationId,
			po.WarehouseId,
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
            sup.ReferenceCode AS SupplierReferenceCode
            FROM     dbo.TbPurchaseOrders po INNER JOIN
                     dbo.TbSuppliers sup ON po.SupplierId = sup.Id
		             where po.IsDeleted = 0 ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwPurchaseOrders] as
            SELECT dbo.TbPurchaseInvoices.Id as PurchaseOrderId,
            dbo.TbPurchaseInvoices.OrganizationId,
            dbo.TbPurchaseInvoices.PaymentTermId,
			dbo.TbPurchaseInvoices.WarehouseId,
            dbo.TbPurchaseInvoices.SupplierId,
            dbo.TbPurchaseInvoices.Type,
            dbo.TbPurchaseInvoices.IssueDate, 
            dbo.TbPurchaseInvoices.DueDate,
            dbo.TbPurchaseInvoices.ReferenceCode,
            dbo.TbPurchaseInvoices.Description,
            dbo.TbPurchaseInvoices.Notes,
            dbo.TbPurchaseInvoices.SubTotal,
            dbo.TbPurchaseInvoices.TotalTax, 
            dbo.TbPurchaseInvoices.NetTotal,
            dbo.TbPurchaseInvoices.IsDeleted,
            dbo.TbPurchaseInvoices.CreatedDateUtc,
            dbo.TbPurchaseInvoices.Status,
            dbo.TbPurchaseInvoices.TotalDiscount,
            dbo.TbSuppliers.Name as SupplierName,
            dbo.TbSuppliers.Phone as SupplierPhone,
            dbo.TbSuppliers.Email as SupplierEmail,
            dbo.TbSuppliers.ReferenceCode AS SupplierReferenceCode
            FROM     dbo.TbPurchaseInvoices INNER JOIN
                     dbo.TbSuppliers ON dbo.TbPurchaseInvoices.SupplierId = dbo.TbSuppliers.Id
		             where Type = 1 -- PurchaseOrder");
        }
    }
}
