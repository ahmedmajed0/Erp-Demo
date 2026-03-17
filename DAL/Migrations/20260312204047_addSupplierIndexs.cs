using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addSupplierIndexs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSuppliers_OrganizationId",
                table: "TbSuppliers");

            migrationBuilder.CreateIndex(
                name: "IX_TbSuppliers_Org_IsDeleted_CreatedDate",
                table: "TbSuppliers",
                columns: new[] { "OrganizationId", "IsDeleted", "CreatedDateUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSuppliers_Org_IsDeleted_CreatedDate",
                table: "TbSuppliers");

            migrationBuilder.CreateIndex(
                name: "IX_TbSuppliers_OrganizationId",
                table: "TbSuppliers",
                column: "OrganizationId");
        }
    }
}
