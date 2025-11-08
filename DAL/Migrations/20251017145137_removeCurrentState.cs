using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class removeCurrentState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransfers_CurrentState",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransferItems_CurrentState",
                table: "TbWarehouseTransferItems");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouses_CurrentState",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbUnits_CurrentState",
                table: "TbUnits");

            migrationBuilder.DropIndex(
                name: "IX_TbTaxes_CurrentState",
                table: "TbTaxes");

            migrationBuilder.DropIndex(
                name: "IX_TbSubscriptions_CurrentState",
                table: "TbSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_CurrentState",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbPlans_CurrentState",
                table: "TbPlans");

            migrationBuilder.DropIndex(
                name: "IX_TbplanFields_CurrentState",
                table: "TbplanFields");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSizes_CurrentState",
                table: "TbOrganizationSizes");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSectors_CurrentState",
                table: "TbOrganizationSectors");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizations_CurrentState",
                table: "TbOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryTransactions_CurrentState",
                table: "TbInventoryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_CurrentState",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbCountries_CurrentState",
                table: "TbCountries");

            migrationBuilder.DropIndex(
                name: "IX_TbClients_CurrentState",
                table: "TbClients");

            migrationBuilder.DropIndex(
                name: "IX_TbChartOfAccounts_CurrentState",
                table: "TbChartOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_TbCategories_CurrentState",
                table: "TbCategories");

            migrationBuilder.DropIndex(
                name: "IX_TbBranchs_CurrentState",
                table: "TbBranchs");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbWarehouseTransferItems");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbWarehouses");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbUnits");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbTaxes");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbSubscriptions");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbPlans");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbplanFields");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbOrganizationSizes");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbOrganizationSectors");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbOrganizations");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbInventoryTransactions");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbInventories");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbClients");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbChartOfAccounts");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbCategories");

            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbBranchs");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouseTransfers",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouseTransferItems",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouses",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbUnits",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbTaxes",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbSubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbProducts",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbPlans",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbplanFields",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSizes",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSectors",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizations",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbInventoryTransactions",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbInventories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbCountries",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbClients",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbChartOfAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbCategories",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbBranchs",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_IsDeleted",
                table: "TbWarehouseTransfers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransferItems_IsDeleted",
                table: "TbWarehouseTransferItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_IsDeleted",
                table: "TbWarehouses",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbUnits_IsDeleted",
                table: "TbUnits",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_IsDeleted",
                table: "TbTaxes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSubscriptions_IsDeleted",
                table: "TbSubscriptions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_IsDeleted",
                table: "TbProducts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPlans_IsDeleted",
                table: "TbPlans",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbplanFields_IsDeleted",
                table: "TbplanFields",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSizes_IsDeleted",
                table: "TbOrganizationSizes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSectors_IsDeleted",
                table: "TbOrganizationSectors",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizations_IsDeleted",
                table: "TbOrganizations",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_IsDeleted",
                table: "TbInventoryTransactions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_IsDeleted",
                table: "TbInventories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCountries_IsDeleted",
                table: "TbCountries",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbClients_IsDeleted",
                table: "TbClients",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbChartOfAccounts_IsDeleted",
                table: "TbChartOfAccounts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCategories_IsDeleted",
                table: "TbCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbBranchs_IsDeleted",
                table: "TbBranchs",
                column: "IsDeleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransfers_IsDeleted",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransferItems_IsDeleted",
                table: "TbWarehouseTransferItems");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouses_IsDeleted",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbUnits_IsDeleted",
                table: "TbUnits");

            migrationBuilder.DropIndex(
                name: "IX_TbTaxes_IsDeleted",
                table: "TbTaxes");

            migrationBuilder.DropIndex(
                name: "IX_TbSubscriptions_IsDeleted",
                table: "TbSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_IsDeleted",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbPlans_IsDeleted",
                table: "TbPlans");

            migrationBuilder.DropIndex(
                name: "IX_TbplanFields_IsDeleted",
                table: "TbplanFields");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSizes_IsDeleted",
                table: "TbOrganizationSizes");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSectors_IsDeleted",
                table: "TbOrganizationSectors");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizations_IsDeleted",
                table: "TbOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryTransactions_IsDeleted",
                table: "TbInventoryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_IsDeleted",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbCountries_IsDeleted",
                table: "TbCountries");

            migrationBuilder.DropIndex(
                name: "IX_TbClients_IsDeleted",
                table: "TbClients");

            migrationBuilder.DropIndex(
                name: "IX_TbChartOfAccounts_IsDeleted",
                table: "TbChartOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_TbCategories_IsDeleted",
                table: "TbCategories");

            migrationBuilder.DropIndex(
                name: "IX_TbBranchs_IsDeleted",
                table: "TbBranchs");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouseTransfers",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbWarehouseTransfers",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouseTransferItems",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbWarehouseTransferItems",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbWarehouses",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbWarehouses",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbUnits",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbUnits",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbTaxes",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbTaxes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbSubscriptions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbSubscriptions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbProducts",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbProducts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbPlans",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbPlans",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbplanFields",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbplanFields",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSizes",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbOrganizationSizes",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizationSectors",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbOrganizationSectors",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbOrganizations",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbOrganizations",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbInventoryTransactions",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbInventoryTransactions",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbInventories",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbInventories",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbCountries",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbCountries",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbClients",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbClients",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbChartOfAccounts",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbChartOfAccounts",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbCategories",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbCategories",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDeleted",
                table: "TbBranchs",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbBranchs",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_CurrentState",
                table: "TbWarehouseTransfers",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransferItems_CurrentState",
                table: "TbWarehouseTransferItems",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_CurrentState",
                table: "TbWarehouses",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbUnits_CurrentState",
                table: "TbUnits",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_CurrentState",
                table: "TbTaxes",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbSubscriptions_CurrentState",
                table: "TbSubscriptions",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_CurrentState",
                table: "TbProducts",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbPlans_CurrentState",
                table: "TbPlans",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbplanFields_CurrentState",
                table: "TbplanFields",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSizes_CurrentState",
                table: "TbOrganizationSizes",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSectors_CurrentState",
                table: "TbOrganizationSectors",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizations_CurrentState",
                table: "TbOrganizations",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_CurrentState",
                table: "TbInventoryTransactions",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_CurrentState",
                table: "TbInventories",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbCountries_CurrentState",
                table: "TbCountries",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbClients_CurrentState",
                table: "TbClients",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbChartOfAccounts_CurrentState",
                table: "TbChartOfAccounts",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbCategories_CurrentState",
                table: "TbCategories",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbBranchs_CurrentState",
                table: "TbBranchs",
                column: "CurrentState");
        }
    }
}
