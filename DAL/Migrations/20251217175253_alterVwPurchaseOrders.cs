using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterVwPurchaseOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwPurchaseOrders as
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
		             where Type = 1 -- PurchaseOrder
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwPurchaseOrders as
            SELECT dbo.TbPurchaseInvoices.Id as PurchaseOrderId,
            dbo.TbPurchaseInvoices.OrganizationId,
            dbo.TbPurchaseInvoices.PaymentTermId,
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
		             where Type = 1 -- PurchaseOrder
            ");
        }
    }
}
