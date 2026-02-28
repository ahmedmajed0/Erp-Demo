using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterDateInTbSalesInvoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SupplyDate",
                table: "TbSalesInvoices",
                newName: "SupplyDateUtc");

            migrationBuilder.RenameColumn(
                name: "IssueDate",
                table: "TbSalesInvoices",
                newName: "IssueDateUtc");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "TbSalesInvoices",
                newName: "DueDateUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SupplyDateUtc",
                table: "TbSalesInvoices",
                newName: "SupplyDate");

            migrationBuilder.RenameColumn(
                name: "IssueDateUtc",
                table: "TbSalesInvoices",
                newName: "IssueDate");

            migrationBuilder.RenameColumn(
                name: "DueDateUtc",
                table: "TbSalesInvoices",
                newName: "DueDate");
        }
    }
}
