using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpCustomerBalancesDashboardKpis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpCustomerBalanceReportKpis
(
    @OrganizationId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(C.Id)                         AS TotalCustomers,
        ISNULL(SUM(INV.TotalInvoices), 0)   AS TotalInvoices,
        ISNULL(SUM(PAY.TotalPaid), 0)       AS TotalPaid,
        ISNULL(SUM(RET.TotalReturns), 0)    AS TotalReturns,
        ISNULL(SUM(CB.Balance), 0)          AS TotalOutstanding
    FROM TbCustomers C
    LEFT JOIN TbCustomerBalances CB
        ON CB.CustomerId = C.Id
        AND CB.OrganizationId = @OrganizationId
    LEFT JOIN (
        SELECT CustomerId, SUM(NetTotal) AS TotalInvoices
        FROM TbSalesInvoices
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY CustomerId
    ) INV ON INV.CustomerId = C.Id
    LEFT JOIN (
        SELECT CustomerId, SUM(TotalAmount) AS TotalPaid
        FROM TbCustomerPaymentVouchers
        WHERE OrganizationId = @OrganizationId
          AND Type = 1
          AND IsDeleted = 0
        GROUP BY CustomerId
    ) PAY ON PAY.CustomerId = C.Id
    LEFT JOIN (
        SELECT CustomerId, SUM(NetTotal) AS TotalReturns
        FROM TbSalesReturns
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY CustomerId
    ) RET ON RET.CustomerId = C.Id
    WHERE C.OrganizationId = @OrganizationId
      AND C.IsDeleted = 0;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS SpCustomerBalanceReportKpis;");
        }
    }
}
