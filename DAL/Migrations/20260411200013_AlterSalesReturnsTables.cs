using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSalesReturnsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturns_OrganizationId",
                table: "TbSalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturnItems_SalesReturnId",
                table: "TbSalesReturnItems");

            migrationBuilder.DropColumn(
                name: "TaxType",
                table: "TbSalesReturnItems");

            migrationBuilder.RenameColumn(
                name: "UsedDate",
                table: "TbSalesReturnUsages",
                newName: "UsedDateUtc");

            migrationBuilder.AddColumn<string>(
                name: "CustomerReferenceCode",
                table: "TbSalesReturns",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesReturnItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturns_OrganizationId_IsDeleted_ReturnDateUtc_ReferenceCode",
                table: "TbSalesReturns",
                columns: new[] { "OrganizationId", "IsDeleted", "ReturnDateUtc", "ReferenceCode" });

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturns_OrganizationId_ReferenceCode",
                table: "TbSalesReturns",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturnItems_SalesReturnId_IsDeleted",
                table: "TbSalesReturnItems",
                columns: new[] { "SalesReturnId", "IsDeleted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturns_OrganizationId_IsDeleted_ReturnDateUtc_ReferenceCode",
                table: "TbSalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturns_OrganizationId_ReferenceCode",
                table: "TbSalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturnItems_SalesReturnId_IsDeleted",
                table: "TbSalesReturnItems");

            migrationBuilder.DropColumn(
                name: "CustomerReferenceCode",
                table: "TbSalesReturns");

            migrationBuilder.RenameColumn(
                name: "UsedDateUtc",
                table: "TbSalesReturnUsages",
                newName: "UsedDate");

            migrationBuilder.AlterColumn<Guid>(
                name: "TaxId",
                table: "TbSalesReturnItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxType",
                table: "TbSalesReturnItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturns_OrganizationId",
                table: "TbSalesReturns",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturnItems_SalesReturnId",
                table: "TbSalesReturnItems",
                column: "SalesReturnId");
        }
    }
}
