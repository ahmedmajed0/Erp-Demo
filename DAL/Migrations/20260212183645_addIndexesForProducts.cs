using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addIndexesForProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbProducts_OrganizationId",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_ProductId",
                table: "TbInventories");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts",
                columns: new[] { "OrganizationId", "CreatedDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories",
                columns: new[] { "ProductId", "OrganizationId" })
                .Annotation("SqlServer:Include", new[] { "AvailableQuantity" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_OrganizationId",
                table: "TbProducts",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_ProductId",
                table: "TbInventories",
                column: "ProductId");
        }
    }
}
