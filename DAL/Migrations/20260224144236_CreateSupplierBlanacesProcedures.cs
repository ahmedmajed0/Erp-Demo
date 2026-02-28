using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSupplierBlanacesProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE SpSupplierBalanceReports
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
        S.Id                            AS SupplierId,
        S.Name                          AS SupplierName,
        S.ReferenceCode                 AS SupplierCode,
        ISNULL(SB.OpeningBalance, 0)    AS OpeningBalance,
        ISNULL(INV.TotalInvoices, 0)    AS TotalInvoices,
        ISNULL(PAY.TotalPaid, 0)        AS TotalPaid,
        ISNULL(RET.TotalReturns, 0)     AS TotalReturns,
        ISNULL(SB.Balance, 0)           AS CurrentBalance,
        COUNT(*) OVER()                 AS TotalCount
    FROM TbSuppliers S
    LEFT JOIN TbSupplierBalances SB
        ON SB.SupplierId = S.Id
        AND SB.OrganizationId = @OrganizationId
    LEFT JOIN (
        SELECT SupplierId, SUM(NetTotal) AS TotalInvoices
        FROM TbPurchaseInvoices
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) INV ON INV.SupplierId = S.Id
    LEFT JOIN (
        SELECT SupplierId, SUM(TotalAmount) AS TotalPaid
        FROM TbSupplierPaymentVouchers
        WHERE OrganizationId = @OrganizationId
          AND Type = 1  -- Payment فقط
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) PAY ON PAY.SupplierId = S.Id
    LEFT JOIN (
        SELECT SupplierId, SUM(NetTotal) AS TotalReturns
        FROM TbPurchaseReturns
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) RET ON RET.SupplierId = S.Id
    WHERE S.OrganizationId = @OrganizationId
      AND S.IsDeleted = 0
      AND (
            @SearchTerm IS NULL
            OR @SearchTerm = ''
            OR S.Name LIKE N'%' + @SearchTerm + N'%'
            OR S.ReferenceCode LIKE N'%' + @SearchTerm + N'%'
          )
    ORDER BY ISNULL(SB.Balance, 0) DESC, S.CreatedDateUtc DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END");


            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpSupplierBalanceReportKpis
(
    @OrganizationId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(S.Id)                         AS TotalSuppliers,
        ISNULL(SUM(INV.TotalInvoices), 0)   AS TotalInvoices,
        ISNULL(SUM(PAY.TotalPaid), 0)       AS TotalPaid,
        ISNULL(SUM(RET.TotalReturns), 0)    AS TotalReturns,
        ISNULL(SUM(SB.Balance), 0)          AS TotalOutstanding
    FROM TbSuppliers S
    LEFT JOIN TbSupplierBalances SB
        ON SB.SupplierId = S.Id
        AND SB.OrganizationId = @OrganizationId
    LEFT JOIN (
        SELECT SupplierId, SUM(NetTotal) AS TotalInvoices
        FROM TbPurchaseInvoices
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) INV ON INV.SupplierId = S.Id
    LEFT JOIN (
        SELECT SupplierId, SUM(TotalAmount) AS TotalPaid
        FROM TbSupplierPaymentVouchers
        WHERE OrganizationId = @OrganizationId
          AND Type = 1  -- Payment فقط
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) PAY ON PAY.SupplierId = S.Id
    LEFT JOIN (
        SELECT SupplierId, SUM(NetTotal) AS TotalReturns
        FROM TbPurchaseReturns
        WHERE OrganizationId = @OrganizationId
          AND Status = 2
          AND IsDeleted = 0
        GROUP BY SupplierId
    ) RET ON RET.SupplierId = S.Id
    WHERE S.OrganizationId = @OrganizationId
      AND S.IsDeleted = 0;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SpSupplierBalanceReports");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SpSupplierBalanceReportKpis");
        }
    }
}
