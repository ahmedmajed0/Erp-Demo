using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTbClientIdAndInventoryOpenBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbClients_TbClientId",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_TbClientId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "TbClientId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "OpeningBalance",
                table: "TbInventories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TbClientId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OpeningBalance",
                table: "TbInventories",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_TbClientId",
                table: "TbProducts",
                column: "TbClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbClients_TbClientId",
                table: "TbProducts",
                column: "TbClientId",
                principalTable: "TbClients",
                principalColumn: "Id");
        }
    }
}
