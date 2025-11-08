using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class LinkWarehouseWithInventTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "TbInventoryTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_WarehouseId",
                table: "TbInventoryTransactions",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbInventoryTransactions_TbWarehouses_WarehouseId",
                table: "TbInventoryTransactions",
                column: "WarehouseId",
                principalTable: "TbWarehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbInventoryTransactions_TbWarehouses_WarehouseId",
                table: "TbInventoryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryTransactions_WarehouseId",
                table: "TbInventoryTransactions");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "TbInventoryTransactions");
        }
    }
}
