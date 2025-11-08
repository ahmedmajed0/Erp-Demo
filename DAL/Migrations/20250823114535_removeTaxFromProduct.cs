using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class removeTaxFromProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbTaxes_TaxId",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_TaxId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "TbProducts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TaxId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_TaxId",
                table: "TbProducts",
                column: "TaxId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbTaxes_TaxId",
                table: "TbProducts",
                column: "TaxId",
                principalTable: "TbTaxes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
