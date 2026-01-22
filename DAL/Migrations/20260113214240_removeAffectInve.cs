using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class removeAffectInve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AffectsInventory",
                table: "TbProducts");

            migrationBuilder.AddColumn<int>(
                name: "ProductType",
                table: "TbSalesReturnItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductType",
                table: "TbSalesQuoteItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductType",
                table: "TbSalesInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "TbSalesReturnItems");

            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "TbSalesQuoteItems");

            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "TbSalesInvoiceItems");

            migrationBuilder.AddColumn<bool>(
                name: "AffectsInventory",
                table: "TbProducts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
