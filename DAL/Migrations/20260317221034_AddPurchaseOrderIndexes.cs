using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseOrderIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_OrganizationId",
                table: "TbPurchaseOrders");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseOrders",
                columns: new[] { "OrganizationId", "IsDeleted", "IssueDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_ReferenceCode",
                table: "TbPurchaseOrders",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_IsDeleted_IssueDateUtc",
                table: "TbPurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_OrganizationId_ReferenceCode",
                table: "TbPurchaseOrders");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_OrganizationId",
                table: "TbPurchaseOrders",
                column: "OrganizationId");
        }
    }
}
