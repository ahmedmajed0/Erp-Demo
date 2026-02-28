using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterDateToUtcInPurchases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReturnDate",
                table: "TbPurchaseReturns",
                newName: "ReturnDateUtc");

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                table: "TbPurchaseOrders",
                newName: "IssueDateUtc");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "TbPurchaseOrders",
                newName: "DueDateUtc");

            migrationBuilder.RenameColumn(
                name: "SupplyDate",
                table: "TbPurchaseInvoices",
                newName: "SupplyDateUtc");

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                table: "TbPurchaseInvoices",
                newName: "IssueDateUtc");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "TbPurchaseInvoices",
                newName: "DueDateUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReturnDateUtc",
                table: "TbPurchaseReturns",
                newName: "ReturnDate");

            migrationBuilder.RenameColumn(
                name: "IssueDateUtc",
                table: "TbPurchaseOrders",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "DueDateUtc",
                table: "TbPurchaseOrders",
                newName: "DueDate");

            migrationBuilder.RenameColumn(
                name: "SupplyDateUtc",
                table: "TbPurchaseInvoices",
                newName: "SupplyDate");

            migrationBuilder.RenameColumn(
                name: "IssueDateUtc",
                table: "TbPurchaseInvoices",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "DueDateUtc",
                table: "TbPurchaseInvoices",
                newName: "DueDate");
        }
    }
}
