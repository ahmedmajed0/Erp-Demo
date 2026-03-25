using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterTbPURInv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseInvoices");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbPurchaseInvoices",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc", "ReferenceCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc_ReferenceCode",
                table: "TbPurchaseInvoices");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseInvoices",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc" });
        }
    }
}
