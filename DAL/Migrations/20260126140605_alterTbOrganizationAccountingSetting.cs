using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterTbOrganizationAccountingSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AllowNegativeInventory",
                table: "TbOrganizationAccountingSettings",
                newName: "AllowNegativeSupplierBalance");

            migrationBuilder.AddColumn<bool>(
                name: "AllowNegativeCustomerBalance",
                table: "TbOrganizationAccountingSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowNegativeCustomerBalance",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.RenameColumn(
                name: "AllowNegativeSupplierBalance",
                table: "TbOrganizationAccountingSettings",
                newName: "AllowNegativeInventory");
        }
    }
}
