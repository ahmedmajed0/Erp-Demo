using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwSupplierPaymentDetails4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER     view [dbo].[VwSupplierPaymentDetails] as
            SELECT 
                sp.Id   ,
                sp.OrganizationId,
                sp.AccountId,
                sp.ReferenceCode,
                sp.TotalAmount, 
                sp.PaymentDateUtc,
                sp.Type,
                sp.IsDeleted,
                sp.Description,
                sp.PayOldFirst, 
				sup.Name AS SupplierName,
				sup.ReferenceCode as SupplierReferenceCode,
                spi.Id AS PaymentItemId,
                spi.PurchaseInvoiceId,
				pi.ReferenceCode as InvoiceReferenceCode,
				pi.DueDateUtc,
                spi.PaidAmount,

                ac.Code AS AccountCode,
                ac.NameAr AS AccountNameAr, 
                ac.NameEn AS AccountNameEn
            FROM dbo.TbSuppliers as sup  
			INNER JOIN dbo.TbSupplierPayments sp ON sup.Id = sp.SupplierId
            INNER JOIN dbo.TbSupplierPaymentItems spi  ON sp.Id = spi.PaymentId
			INNER JOIN dbo.TbPurchaseInvoices pi ON pi.Id = spi.PurchaseInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac ON sp.AccountId = ac.Id;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
