using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSpGetSuppliersWithBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpGetSuppliersWithBalances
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
    
    ;WITH SupplierCalculations AS (
        SELECT 
            s.Id,
            s.OrganizationId,
            s.Name,
            s.Phone,
            s.Email,
            s.ReferenceCode,
            s.BusinessName,
            s.VATNumber,
            s.WebsiteURL,
            s.CreatedDateUtc,
			s.IsDeleted,
            
            -- purchases
            ISNULL(pi.TotalPurchases, 0) AS TotalPurchases,
            
            -- returns
            ISNULL(pr.TotalReturns, 0) AS TotalReturns,
            
            -- payments
            ISNULL(spv.TotalPayments, 0) AS TotalPayments,
            
            -- receipts
            ISNULL(spv.TotalReceipts, 0) AS TotalReceipts,        
            
            -- onoverdue
            ISNULL(ovd.OverdueBalance, 0) AS OverdueBalance,
            ISNULL(ovd.OverdueCount, 0) AS OverdueInvoicesCount
            
        FROM TbSuppliers s WITH (NOLOCK)
        
        -- purchases
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(NetTotal) AS TotalPurchases
            FROM TbPurchaseInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) pi ON s.Id = pi.SupplierId
        
        -- returns
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(NetTotal) AS TotalReturns
            FROM TbPurchaseReturns WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) pr ON s.Id = pr.SupplierId
        
        -- payments and receipts
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(CASE WHEN Type = 1 THEN TotalAmount ELSE 0 END) AS TotalPayments,
                SUM(CASE WHEN Type = 2 THEN TotalAmount ELSE 0 END) AS TotalReceipts
            FROM TbSupplierPaymentVouchers WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) spv ON s.Id = spv.SupplierId
        
        -- overdue
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(RemainingAmountToPay) AS OverdueBalance,
                COUNT(*) AS OverdueCount
            FROM TbPurchaseInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
              AND DueDate < GETDATE()
              AND RemainingAmountToPay > 0
              AND PaymentStatus != 2 -- fully paid
            GROUP BY SupplierId
        ) ovd ON s.Id = ovd.SupplierId
        
        WHERE s.OrganizationId = @OrganizationId
          AND s.IsDeleted = @IsDeleted
          AND (
              @SearchTerm IS NULL 
              OR s.Name LIKE '%' + @SearchTerm + '%'
              OR s.Phone LIKE '%' + @SearchTerm + '%'
              OR s.ReferenceCode LIKE '%' + @SearchTerm + '%'
          )
    )
    
    SELECT 
        *,
        (TotalPurchases - ABS(TotalReturns) - TotalPayments + TotalReceipts) AS Balance,
        COUNT(*) OVER() AS TotalRecords
    FROM SupplierCalculations
    WHERE (@OverdueOnly = 0 OR OverdueBalance > 0)
    ORDER BY Name ASC  
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpGetSuppliersWithBalances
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
    
    ;WITH SupplierCalculations AS (
        SELECT 
            s.Id,
            s.OrganizationId,
            s.Name,
            s.Phone,
            s.Email,
            s.ReferenceCode,
            s.BusinessName,
            s.VATNumber,
            s.WebsiteURL,
            s.CreatedDateUtc,
			s.IsDeleted,
            
            -- purchases
            ISNULL(pi.TotalPurchases, 0) AS TotalPurchases,
            
            -- returns
            ISNULL(pr.TotalReturns, 0) AS TotalReturns,
            
            -- payments
            ISNULL(spv.TotalPayments, 0) AS TotalPayments,
            
            -- receipts
            ISNULL(spv.TotalReceipts, 0) AS TotalReceipts,        
            
            -- onoverdue
            ISNULL(ovd.OverdueBalance, 0) AS OverdueBalance,
            ISNULL(ovd.OverdueCount, 0) AS OverdueInvoicesCount
            
        FROM TbSuppliers s WITH (NOLOCK)
        
        -- purchases
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(NetTotal) AS TotalPurchases
            FROM TbPurchaseInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) pi ON s.Id = pi.SupplierId
        
        -- returns
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(NetTotal) AS TotalReturns
            FROM TbPurchaseReturns WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) pr ON s.Id = pr.SupplierId
        
        -- payments and receipts
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(CASE WHEN Type = 1 THEN TotalAmount ELSE 0 END) AS TotalPayments,
                SUM(CASE WHEN Type = 2 THEN TotalAmount ELSE 0 END) AS TotalReceipts
            FROM TbSupplierPaymentVouchers WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
            GROUP BY SupplierId
        ) spv ON s.Id = spv.SupplierId
        
        -- overdue
        LEFT JOIN (
            SELECT 
                SupplierId,
                SUM(RemainingAmountToPay) AS OverdueBalance,
                COUNT(*) AS OverdueCount
            FROM TbPurchaseInvoices WITH (NOLOCK)
            WHERE OrganizationId = @OrganizationId
              AND IsDeleted = 0
              AND DueDate < GETDATE()
              AND RemainingAmountToPay > 0
              AND PaymentStatus != 2 -- fully paid
            GROUP BY SupplierId
        ) ovd ON s.Id = ovd.SupplierId
        
        WHERE s.OrganizationId = @OrganizationId
          AND s.IsDeleted = @IsDeleted
          AND (
              @SearchTerm IS NULL 
              OR s.Name LIKE '%' + @SearchTerm + '%'
              OR s.Phone LIKE '%' + @SearchTerm + '%'
              OR s.ReferenceCode LIKE '%' + @SearchTerm + '%'
          )
    )
    
    SELECT 
        *,
        (TotalPurchases - ABS(TotalReturns) - TotalPayments + TotalReceipts) AS Balance,
        COUNT(*) OVER() AS TotalCount
    FROM SupplierCalculations
    WHERE (@OverdueOnly = 0 OR OverdueBalance > 0)
    ORDER BY Name ASC  
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO");
        }
    }
}
