using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwCustomerPaymentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW VwCustomerPaymentDetails AS
            SELECT 
                cpv.Id AS VoucherId,
                cpv.OrganizationId,
                cpv.AccountId,
                cpv.ReferenceCode,
                cpv.TotalAmount, 
                cpv.PaymentDate,
                cpv.Type,
                cpv.IsDeleted,
                cpv.Description,
                cpv.PayOldFirst, 

                cpvi.Id AS VoucherItemId,
                cpvi.SalesInvoiceId,
				si.ReferenceCode as InvoiceReferenceCode,
                cpvi.PaidAmount,

                ac.Code AS AccountCode,
                ac.NameAr AS AccountNameAr, 
                ac.NameEn AS AccountNameEn
            FROM dbo.TbCustomerPaymentVouchers cpv
            INNER JOIN dbo.TbCustomerPaymentVoucherItems cpvi 
                ON cpv.Id = cpvi.VoucherId
			INNER JOIN dbo.TbSalesInvoices si
				ON si.Id = cpvi.SalesInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON cpv.AccountId = ac.Id;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS VwCustomerPaymentDetails;");
        }
    }
}
