using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class LinkWithContactInfosAndAddres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferenceType",
                table: "TbContactInfo");

            migrationBuilder.DropColumn(
                name: "ReferenceType",
                table: "TbAddresses");

            migrationBuilder.RenameColumn(
                name: "ReferenceId",
                table: "TbContactInfo",
                newName: "SupplierId");

            migrationBuilder.RenameColumn(
                name: "ReferenceId",
                table: "TbAddresses",
                newName: "SupplierId");

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerId",
                table: "TbContactInfo",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CustomerId",
                table: "TbAddresses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbContactInfo_CustomerId",
                table: "TbContactInfo",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbContactInfo_SupplierId",
                table: "TbContactInfo",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_TbAddresses_CustomerId",
                table: "TbAddresses",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbAddresses_SupplierId",
                table: "TbAddresses",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbAddresses_TbCustomers_CustomerId",
                table: "TbAddresses",
                column: "CustomerId",
                principalTable: "TbCustomers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbAddresses_TbSuppliers_SupplierId",
                table: "TbAddresses",
                column: "SupplierId",
                principalTable: "TbSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbContactInfo_TbCustomers_CustomerId",
                table: "TbContactInfo",
                column: "CustomerId",
                principalTable: "TbCustomers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbContactInfo_TbSuppliers_SupplierId",
                table: "TbContactInfo",
                column: "SupplierId",
                principalTable: "TbSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbAddresses_TbCustomers_CustomerId",
                table: "TbAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_TbAddresses_TbSuppliers_SupplierId",
                table: "TbAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_TbContactInfo_TbCustomers_CustomerId",
                table: "TbContactInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_TbContactInfo_TbSuppliers_SupplierId",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbContactInfo_CustomerId",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbContactInfo_SupplierId",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbAddresses_CustomerId",
                table: "TbAddresses");

            migrationBuilder.DropIndex(
                name: "IX_TbAddresses_SupplierId",
                table: "TbAddresses");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "TbContactInfo");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "TbAddresses");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "TbContactInfo",
                newName: "ReferenceId");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "TbAddresses",
                newName: "ReferenceId");

            migrationBuilder.AddColumn<int>(
                name: "ReferenceType",
                table: "TbContactInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReferenceType",
                table: "TbAddresses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
