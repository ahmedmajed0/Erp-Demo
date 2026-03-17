using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSpSupplierFinancialSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER     PROCEDURE [dbo].[SpSupplierFinancialSummary]
            @OrganizationId UNIQUEIDENTIFIER,
            @SupplierId UNIQUEIDENTIFIER
            AS
            BEGIN
                SET NOCOUNT ON;
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

                DECLARE 
                    @TotalInvoicesAmount      DECIMAL(18,2),
                    @InvoicesCount            INT,
                    @TotalOutstandingAmount   DECIMAL(18,2),
                    @TotalOverdueAmount       DECIMAL(18,2);

                /* ===============================
                   Purchase Invoices Aggregates (ONE SCAN)
                   =============================== */
                SELECT
                    @TotalInvoicesAmount = ISNULL(SUM(NetTotal), 0),
                    @InvoicesCount       = COUNT(*),
                    @TotalOutstandingAmount = ISNULL(SUM(RemainingAmountToPay), 0),
                    @TotalOverdueAmount = ISNULL(
                        SUM(
                            CASE 
                                WHEN DueDateUtc < CAST(GETDATE() AS DATE)
                                     AND RemainingAmountToPay > 0
                                THEN RemainingAmountToPay
                                ELSE 0
                            END
                        ),
                    0)
                FROM TbPurchaseInvoices
                WHERE OrganizationId = @OrganizationId
                  AND SupplierId = @SupplierId
                  AND IsDeleted = 0
                  AND Status = 2; -- Approved

                /* ===============================
                   Result
                   =============================== */
                SELECT
                    @TotalInvoicesAmount    AS TotalInvoicesAmount,
                    @InvoicesCount          AS InvoicesCount,
                    @TotalOutstandingAmount AS TotalOutstandingAmount,
                    @TotalOverdueAmount     AS TotalOverdueAmount;
            END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
