using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpGetCustomersWithBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpGetCustomersWithBalances
    @OrganizationId UNIQUEIDENTIFIER,
    @SearchTerm NVARCHAR(100) = NULL,
    @IsDeleted BIT = 0,
    @OverdueOnly BIT = 0,
    @PageNumber INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    ;WITH CustomerCalculations AS (
        SELECT 
            c.Id,
            c.OrganizationId,
            c.Name,
            c.Phone,
            c.Email,
            c.ReferenceCode,
            c.BusinessName,
            c.VATNumber,
            c.WebsiteUrl,
            c.IsBusinessCustomer,
            c.CreatedDateUtc,
            c.IsDeleted,
            
            -- Sales invoices
            ISNULL(si.TotalSales, 0) AS TotalSales,
            
            -- Sales returns
            ISNULL(sr.TotalReturns, 0) AS TotalReturns,
            
            -- Receipts (customer payments to us)
            ISNULL(cpv.TotalReceipts, 0) AS TotalReceipts,
            
            -- Payments (we pay customer - refunds)
            ISNULL(cpv.TotalPayments, 0) AS TotalPayments,
            
            -- Overdue invoices
            ISNULL(ovd.OverdueBalance, 0) AS OverdueBalance,
            ISNULL(ovd.OverdueCount, 0) AS OverdueInvoicesCount
            
        FROM TbCustomers c WITH (NOLOCK)
        
        -- Sales invoices
        LEFT JOIN (
            SELECT 
                CustomerId,
                SUM(NetTotal) AS TotalSales
            FROM TbSalesInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY CustomerId
        ) si ON c.Id = si.CustomerId
        
        -- Sales returns
        LEFT JOIN (
            SELECT 
                CustomerId,
                SUM(NetTotal) AS TotalReturns
            FROM TbSalesReturns WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY CustomerId
        ) sr ON c.Id = sr.CustomerId
        
        -- Customer payment vouchers (receipts and payments)
        LEFT JOIN (
            SELECT 
                CustomerId,
                SUM(CASE WHEN Type = 1 THEN TotalAmount ELSE 0 END) AS TotalReceipts,
                SUM(CASE WHEN Type = 2 THEN TotalAmount ELSE 0 END) AS TotalPayments
            FROM TbCustomerPaymentVouchers WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY CustomerId
        ) cpv ON c.Id = cpv.CustomerId
        
        -- Overdue invoices
        LEFT JOIN (
            SELECT 
                CustomerId,
                SUM(RemainingAmountToPay) AS OverdueBalance,
                COUNT(*) AS OverdueCount
            FROM TbSalesInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
              AND DueDate < GETDATE()
              AND RemainingAmountToPay > 0
              AND PaymentStatus != 2 -- Not fully paid
            GROUP BY CustomerId
        ) ovd ON c.Id = ovd.CustomerId
        
        WHERE c.OrganizationId = @OrganizationId
          AND c.IsDeleted = @IsDeleted
          AND (
              @SearchTerm IS NULL 
              OR c.Name LIKE '%' + @SearchTerm + '%'
              OR c.Phone LIKE '%' + @SearchTerm + '%'
              OR c.ReferenceCode LIKE '%' + @SearchTerm + '%'
              OR c.BusinessName LIKE '%' + @SearchTerm + '%'
          )
    )
    
    SELECT 
        *,
        -- Customer balance: Sales - Returns - Receipts + Payments
        -- Positive balance means customer owes us money
        (TotalSales - ABS(TotalReturns) - TotalReceipts + TotalPayments) AS Balance,
        COUNT(*) OVER() AS TotalCount
    FROM CustomerCalculations
    WHERE (@OverdueOnly = 0 OR OverdueBalance > 0)
    ORDER BY Name ASC  
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
