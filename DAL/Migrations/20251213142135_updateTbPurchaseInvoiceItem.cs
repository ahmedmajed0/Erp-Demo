using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class updateTbPurchaseInvoiceItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductDescription",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "ProductName",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropColumn(
                name: "ProductSKU",
                table: "TbPurchaseInvoiceItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductDescription",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductName",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProductSKU",
                table: "TbPurchaseInvoiceItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
