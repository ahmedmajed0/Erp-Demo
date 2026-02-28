using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addCountryIdToOrg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                table: "TbOrganizations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyCode",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencySymbol",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DateFormat",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "TbCountries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Flag",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "TbCountries",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneCode",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TimeZoneId",
                table: "TbCountries",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizations_CountryId",
                table: "TbOrganizations",
                column: "CountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizations_TbCountries_CountryId",
                table: "TbOrganizations",
                column: "CountryId",
                principalTable: "TbCountries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizations_TbCountries_CountryId",
                table: "TbOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizations_CountryId",
                table: "TbOrganizations");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "TbOrganizations");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "CurrencyCode",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "CurrencySymbol",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "DateFormat",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "Flag",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "PhoneCode",
                table: "TbCountries");

            migrationBuilder.DropColumn(
                name: "TimeZoneId",
                table: "TbCountries");
        }
    }
}
