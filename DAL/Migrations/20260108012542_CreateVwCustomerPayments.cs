using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwCustomerPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW VwCustomerPayments AS
                SELECT
                cpv.Id AS VoucherId,
                cpv.OrganizationId,
                cpv.CustomerId,
                cpv.AccountId, 
                cpv.ReferenceCode,
                cpv.TotalAmount,
                cpv.PaymentDate,
                cpv.Type,
                cpv.IsDeleted, 
                cpv.CreatedDateUtc,
                cpv.Description,
                cpv.PayOldFirst,
                cust.Name as CustomerName, 
                cust.Phone as CustomerPhone,
                cust.Email as CustomerEmail, 
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbCustomerPaymentVouchers  cpv INNER JOIN
                                  dbo.TbCustomers cust ON cpv.CustomerId = cust.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON cpv.AccountId = acc.Id
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwCustomerPayments");
        }
    }
}
