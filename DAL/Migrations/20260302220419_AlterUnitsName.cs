using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterUnitsName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TitleEn",
                table: "TbUnits",
                newName: "NameEn");

            migrationBuilder.RenameColumn(
                name: "TitleAr",
                table: "TbUnits",
                newName: "NameAr");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "TbUnits",
                newName: "TitleEn");

            migrationBuilder.RenameColumn(
                name: "NameAr",
                table: "TbUnits",
                newName: "TitleAr");
        }
    }
}
