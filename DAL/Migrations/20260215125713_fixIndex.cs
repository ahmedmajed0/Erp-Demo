using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class fixIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbInventories_OrganizationId",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_Org_Product",
                table: "TbInventories",
                columns: new[] { "OrganizationId", "ProductId" })
                .Annotation("SqlServer:Include", new[] { "AvailableQuantity" });

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_ProductId",
                table: "TbInventories",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbInventories_Org_Product",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_ProductId",
                table: "TbInventories");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_OrganizationId",
                table: "TbInventories",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories",
                columns: new[] { "ProductId", "OrganizationId" });
        }
    }
}
