using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbUnits_OrganizationId",
                table: "TbUnits");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbCategories_OrganizationId",
                table: "TbCategories");

            migrationBuilder.CreateIndex(
                name: "IX_TbUnits_Org_Deleted_Created",
                table: "TbUnits",
                columns: new[] { "OrganizationId", "IsDeleted", "CreatedDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts",
                columns: new[] { "OrganizationId", "IsDeleted", "CreatedDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories",
                columns: new[] { "ProductId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_TbCategories_Org_Deleted_Created",
                table: "TbCategories",
                columns: new[] { "OrganizationId", "IsDeleted", "CreatedDateUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbUnits_Org_Deleted_Created",
                table: "TbUnits");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbCategories_Org_Deleted_Created",
                table: "TbCategories");

            migrationBuilder.CreateIndex(
                name: "IX_TbUnits_OrganizationId",
                table: "TbUnits",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_Org_CreatedDate",
                table: "TbProducts",
                columns: new[] { "OrganizationId", "CreatedDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_Product_Org",
                table: "TbInventories",
                columns: new[] { "ProductId", "OrganizationId" })
                .Annotation("SqlServer:Include", new[] { "AvailableQuantity" });

            migrationBuilder.CreateIndex(
                name: "IX_TbCategories_OrganizationId",
                table: "TbCategories",
                column: "OrganizationId");
        }
    }
}
