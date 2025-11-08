using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class linkUnitAndCategoriesWithOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbCategories_TbClients_ClientId",
                table: "TbCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUnits_TbClients_ClientId",
                table: "TbUnits");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "TbUnits",
                newName: "OrganizationId");

            migrationBuilder.RenameIndex(
                name: "IX_TbUnits_ClientId",
                table: "TbUnits",
                newName: "IX_TbUnits_OrganizationId");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "TbCategories",
                newName: "OrganizationId");

            migrationBuilder.RenameIndex(
                name: "IX_TbCategories_ClientId",
                table: "TbCategories",
                newName: "IX_TbCategories_OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits");

            migrationBuilder.RenameColumn(
                name: "OrganizationId",
                table: "TbUnits",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_TbUnits_OrganizationId",
                table: "TbUnits",
                newName: "IX_TbUnits_ClientId");

            migrationBuilder.RenameColumn(
                name: "OrganizationId",
                table: "TbCategories",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_TbCategories_OrganizationId",
                table: "TbCategories",
                newName: "IX_TbCategories_ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbCategories_TbClients_ClientId",
                table: "TbCategories",
                column: "ClientId",
                principalTable: "TbClients",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbUnits_TbClients_ClientId",
                table: "TbUnits",
                column: "ClientId",
                principalTable: "TbClients",
                principalColumn: "Id");
        }
    }
}
