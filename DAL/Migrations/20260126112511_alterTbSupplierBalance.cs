using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterTbSupplierBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CurrentBalance",
                table: "TbSupplierBalances",
                newName: "DebitTotal");

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "TbSupplierBalances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CreditTotal",
                table: "TbSupplierBalances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "TbSupplierBalances");

            migrationBuilder.DropColumn(
                name: "CreditTotal",
                table: "TbSupplierBalances");

            migrationBuilder.RenameColumn(
                name: "DebitTotal",
                table: "TbSupplierBalances",
                newName: "CurrentBalance");
        }
    }
}
