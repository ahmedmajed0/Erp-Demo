using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addIsDeletedToBaseEnitiy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouseTransfers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbTransferItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbTaxes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbSubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbProducts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbplanFields",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSizes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSectors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbInventoryTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbInventories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbCountries",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbClients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbChartOfAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbCategories",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TbBranchs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbWarehouses");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbUnits");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbTransferItems");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbTaxes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbSubscriptions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbPlans");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbplanFields");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbOrganizationSizes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbOrganizationSectors");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbOrganizations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbInventoryTransactions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbInventories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbClients");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbChartOfAccounts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbCategories");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TbBranchs");
        }
    }
}
