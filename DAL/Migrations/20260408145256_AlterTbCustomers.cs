using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterTbCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbCustomers_OrganizationId",
                table: "TbCustomers");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TbCustomers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomers_Org_IsDeleted_CreatedDate",
                table: "TbCustomers",
                columns: new[] { "OrganizationId", "IsDeleted", "CreatedDateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomers_Org_Status_IsDeleted",
                table: "TbCustomers",
                columns: new[] { "OrganizationId", "Status", "IsDeleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbCustomers_Org_IsDeleted_CreatedDate",
                table: "TbCustomers");

            migrationBuilder.DropIndex(
                name: "IX_TbCustomers_Org_Status_IsDeleted",
                table: "TbCustomers");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TbCustomers");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomers_OrganizationId",
                table: "TbCustomers",
                column: "OrganizationId");
        }
    }
}
