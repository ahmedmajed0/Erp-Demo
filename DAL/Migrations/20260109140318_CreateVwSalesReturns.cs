using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwSalesReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW VwSalesReturns AS
            SELECT 
                sr.Id,
                sr.OrganizationId,
                sr.OriginalInvoiceId,
				si.ReferenceCode as OriginalInvoiceRefCode,
				si.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
                sr.CustomerId,
                sr.WarehouseId,
                sr.Status, 
                sr.ReturnDate,
                sr.ReferenceCode,
                sr.Reason,
                sr.SubTotal,
                sr.TotalTax, 
                sr.TotalDiscount,
                sr.NetTotal,
                sr.AvailableBalance, 
                sr.IsDeleted,
                sr.CustomerName,
				sr.CustomerVATNumber
            FROM dbo.TbSalesReturns sr
			INNER JOIN dbo.TbSalesInvoices si
				ON sr.OriginalInvoiceId = si.Id
            WHERE sr.IsDeleted = 0;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP VIEW IF EXISTS VwSalesReturns;");
        }
    }
}
