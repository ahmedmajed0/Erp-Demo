using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class DROPSpCustomerBalancesReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE [dbo].[SpCustomerBalancesReport]");

            migrationBuilder.Sql(@"CREATE   PROCEDURE [dbo].[SpCustomerBalanceReports]
            (
                @OrganizationId UNIQUEIDENTIFIER,
                @SearchTerm     NVARCHAR(100) = NULL,
                @PageNumber     INT = 1,
                @PageSize       INT = 10
            )
            AS
            BEGIN
                SET NOCOUNT ON;

                IF @PageNumber < 1
                    SET @PageNumber = 1;

                IF @PageSize < 1 OR @PageSize > 100
                    SET @PageSize = 10;

                DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

                SELECT
                    C.Id                            AS CustomerId,
                    C.Name                          AS CustomerName,
                    C.ReferenceCode                 AS CustomerCode,
                    ISNULL(CB.OpeningBalance, 0)    AS OpeningBalance,
                    ISNULL(INV.TotalInvoices, 0)    AS TotalInvoices,
                    ISNULL(PAY.TotalPaid, 0)        AS TotalPaid,
                    ISNULL(RET.TotalReturns, 0)     AS TotalReturns,
                    ISNULL(CB.Balance, 0)           AS CurrentBalance,
                    COUNT(*) OVER()                 AS TotalCount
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
                  AND C.IsDeleted = 0
                  AND (
                        @SearchTerm IS NULL
                        OR @SearchTerm = ''
                        OR C.Name LIKE N'%' + @SearchTerm + N'%'
                        OR C.ReferenceCode LIKE N'%' + @SearchTerm + N'%'
                      )
	            ORDER BY ISNULL(CB.Balance, 0) DESC, C.CreatedDateUtc DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
            END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
