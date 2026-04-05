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
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwSupplierPayments] as
                SELECT
                spv.Id,
                spv.OrganizationId,
                spv.SupplierId,
                spv.AccountId, 
                spv.ReferenceCode,
                spv.TotalAmount,
                spv.PaymentDateUtc,
                spv.Type,
                spv.IsDeleted, 
                spv.Description,
                spv.PayOldFirst,
                sup.Name as SupplierName, 
                sup.ReferenceCode as SupplierReferenceCode,
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbSupplierPayments  spv INNER JOIN
                                  dbo.TbSuppliers sup ON spv.SupplierId = sup.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON spv.AccountId = acc.Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
