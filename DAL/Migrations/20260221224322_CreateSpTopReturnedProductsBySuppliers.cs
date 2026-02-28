using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpTopReturnedProductsBySuppliers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE SpTopReturnedProductsBySuppliers
(
    @OrganizationId UNIQUEIDENTIFIER,
    @StartDateUtc   DATETIME = NULL,
    @EndDateUtc     DATETIME = NULL,
    @WarehouseId    UNIQUEIDENTIFIER = NULL,
    @SupplierId     UNIQUEIDENTIFIER = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Now DATETIME = GETUTCDATE();

    -- Default: الشهر الحالي
    IF @StartDateUtc IS NULL
        SET @StartDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now), 0);

    IF @EndDateUtc IS NULL
        SET @EndDateUtc = DATEADD(MONTH, DATEDIFF(MONTH, 0, @Now) + 1, 0);

    SELECT TOP 5
        RI.ProductId,
        RI.ProductName,
        RI.ProductCode,
        RI.UnitOfMeasure,
        R.SupplierId,
        R.SupplierName,
        R.SupplierReferenceCode,
        R.SupplierVATNumber,
        COUNT(*)                 AS ReturnCount,
        SUM(RI.ReturnedQuantity) AS TotalReturnedQuantity,
        SUM(RI.TotalPrice)       AS TotalReturnValue
    FROM TbPurchaseReturnItems RI
    INNER JOIN TbPurchaseReturns R ON R.Id = RI.PurchaseReturnId
    WHERE R.OrganizationId = @OrganizationId
      AND R.ReturnDateUtc >= @StartDateUtc
      AND R.ReturnDateUtc <  @EndDateUtc
      AND R.Status    = 2
      AND R.IsDeleted = 0
      AND RI.IsDeleted = 0
      AND (@WarehouseId IS NULL OR R.WarehouseId = @WarehouseId)
      AND (@SupplierId  IS NULL OR R.SupplierId  = @SupplierId)
    GROUP BY
        RI.ProductId,
        RI.ProductName,
        RI.ProductCode,
        RI.UnitOfMeasure,
        R.SupplierId,
        R.SupplierName,
        R.SupplierReferenceCode,
        R.SupplierVATNumber
    ORDER BY TotalReturnedQuantity DESC;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS SpTopReturnedProductsBySuppliers");
        }
    }
}
