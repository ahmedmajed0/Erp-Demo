using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwSupplierPaymentVoucherWithItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwSupplierPaymentVoucherWithItems as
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
                spvi.PaidAmount,

                ac.Code             AS AccountCode,
                ac.NameAr           AS AccountNameAr, 
                ac.NameEn           AS AccountNameEn
            FROM dbo.TbSupplierPaymentVouchers spv
            INNER JOIN dbo.TbSupplierPaymentVoucherItems spvi 
                ON spv.Id = spvi.VoucherId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON spv.AccountId = ac.Id;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop view VwSupplierPaymentVoucherWithItems");
        }
    }
}
