using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesPurchaseInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId",
                table: "TbPurchaseInvoices");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseInvoices",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_ReferenceCode",
                table: "TbPurchaseInvoices",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId_ReferenceCode",
                table: "TbPurchaseInvoices");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_OrganizationId",
                table: "TbPurchaseInvoices",
                column: "OrganizationId");
        }
    }
}
