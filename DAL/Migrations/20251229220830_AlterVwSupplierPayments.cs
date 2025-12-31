using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwSupplierPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwSupplierPayments as
                SELECT
                spv.Id AS VoucherId,
                spv.OrganizationId,
                spv.SupplierId,
                spv.AccountId, 
                spv.ReferenceCode,
                spv.TotalAmount,
                spv.PaymentDate,
                spv.Type,
                spv.IsDeleted, 
                spv.CreatedDateUtc,
                spv.Description,
                spv.PayOldFirst,
                sup.Name as SupplierName, 
                sup.Phone as SupplierPhone,
                sup.Email as SupplierEmail, 
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbSupplierPaymentVouchers  spv INNER JOIN
                                  dbo.TbSuppliers sup ON spv.SupplierId = sup.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON spv.AccountId = acc.Id
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"alter view VwSupplierPayments as
                SELECT
                spv.Id AS VoucherId,
                spv.OrganizationId,
                spv.SupplierId,
                spv.AccountId, 
                spv.ReferenceCode,
                spv.TotalAmount,
                spv.PaymentDate,
                spv.IsDeleted, 
                spv.CreatedDateUtc,
                spv.Description,
                spv.PayOldFirst,
                sup.Name as SupplierName, 
                sup.Phone as SupplierPhone,
                sup.Email as SupplierEmail, 
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbSupplierPaymentVouchers  spv INNER JOIN
                                  dbo.TbSuppliers sup ON spv.SupplierId = sup.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON spv.AccountId = acc.Id
                ");
        }
    }
}
