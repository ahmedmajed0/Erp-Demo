using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addTransferStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransferDate",
                table: "TbWarehouseTransfers");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TbWarehouseTransfers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferDateUTC",
                table: "TbWarehouseTransfers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropColumn(
                name: "TransferDateUTC",
                table: "TbWarehouseTransfers");

            migrationBuilder.AddColumn<DateTime>(
                name: "TransferDate",
                table: "TbWarehouseTransfers",
                type: "datetime2",
                nullable: true);
        }
    }
}
