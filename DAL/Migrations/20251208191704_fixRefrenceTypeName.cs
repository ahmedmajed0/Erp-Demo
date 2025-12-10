using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class fixRefrenceTypeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefrenceType",
                table: "TbBankAccounts",
                newName: "ReferenceType");

            migrationBuilder.RenameColumn(
                name: "RefrenceType",
                table: "TbAddresses",
                newName: "ReferenceType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReferenceType",
                table: "TbBankAccounts",
                newName: "RefrenceType");

            migrationBuilder.RenameColumn(
                name: "ReferenceType",
                table: "TbAddresses",
                newName: "RefrenceType");
        }
    }
}
