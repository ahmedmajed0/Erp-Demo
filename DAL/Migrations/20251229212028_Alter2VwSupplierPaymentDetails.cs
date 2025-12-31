using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Alter2VwSupplierPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwSupplierPaymentDetails] as
            SELECT 
                spv.Id              AS VoucherId,
                spv.OrganizationId,
                spv.AccountId,
                spv.ReferenceCode,
                spv.TotalAmount, 
                spv.PaymentDate,
                spv.Type,
                spv.IsDeleted,
                spv.Description,
                spv.PayOldFirst, 

                spvi.Id             AS VoucherItemId,
                spvi.PurchaseInvoiceId,
				pi.ReferenceCode as InvoiceReferenceCode,
                spvi.PaidAmount,

                ac.Code             AS AccountCode,
                ac.NameAr           AS AccountNameAr, 
                ac.NameEn           AS AccountNameEn
            FROM dbo.TbSupplierPaymentVouchers spv
            INNER JOIN dbo.TbSupplierPaymentVoucherItems spvi 
                ON spv.Id = spvi.VoucherId
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pi.Id = spvi.PurchaseInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON spv.AccountId = ac.Id;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER view [dbo].[VwSupplierPaymentDetails] as
            SELECT 
                spv.Id              AS VoucherId,
                spv.OrganizationId,
                spv.AccountId,
                spv.ReferenceCode,
                spv.TotalAmount, 
                spv.PaymentDate,
                spv.IsDeleted,
                spv.Description,
                spv.PayOldFirst, 

                spvi.Id             AS VoucherItemId,
                spvi.PurchaseInvoiceId,
				pi.ReferenceCode as InvoiceReferenceCode,
                spvi.PaidAmount,

                ac.Code             AS AccountCode,
                ac.NameAr           AS AccountNameAr, 
                ac.NameEn           AS AccountNameEn
            FROM dbo.TbSupplierPaymentVouchers spv
            INNER JOIN dbo.TbSupplierPaymentVoucherItems spvi 
                ON spv.Id = spvi.VoucherId
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pi.Id = spvi.PurchaseInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON spv.AccountId = ac.Id;");
        }
    }
}
