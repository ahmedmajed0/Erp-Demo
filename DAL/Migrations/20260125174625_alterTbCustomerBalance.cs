using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterTbCustomerBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CurrentBalance",
                table: "TbCustomerBalances",
                newName: "DebitTotal");

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "TbCustomerBalances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CreditTotal",
                table: "TbCustomerBalances",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "TbCustomerBalances");

            migrationBuilder.DropColumn(
                name: "CreditTotal",
                table: "TbCustomerBalances");

            migrationBuilder.RenameColumn(
                name: "DebitTotal",
                table: "TbCustomerBalances",
                newName: "CurrentBalance");
        }
    }
}
