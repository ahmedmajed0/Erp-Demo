using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class updateTitleAr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TitleEn",
                table: "TbCategories",
                newName: "NameEn");

            migrationBuilder.RenameColumn(
                name: "TitleAr",
                table: "TbCategories",
                newName: "NameAr");

            migrationBuilder.AlterColumn<Guid>(
                name: "OrganizationId",
                table: "TbCategories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "TbCategories",
                newName: "TitleEn");

            migrationBuilder.RenameColumn(
                name: "NameAr",
                table: "TbCategories",
                newName: "TitleAr");

            migrationBuilder.AlterColumn<Guid>(
                name: "OrganizationId",
                table: "TbCategories",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");
        }
    }
}
