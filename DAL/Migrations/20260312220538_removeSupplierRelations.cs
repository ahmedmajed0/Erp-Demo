using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class removeSupplierRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbAddresses_TbSuppliers_SupplierId",
                table: "TbAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_TbBankAccounts_TbSuppliers_ReferenceId",
                table: "TbBankAccounts");

            migrationBuilder.DropForeignKey(
                name: "FK_TbContactInfo_TbSuppliers_SupplierId",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbContactInfo_SupplierId",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbBankAccounts_ReferenceId",
                table: "TbBankAccounts");

            migrationBuilder.DropIndex(
                name: "IX_TbAddresses_SupplierId",
                table: "TbAddresses");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "TbContactInfo");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "TbAddresses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SupplierId",
                table: "TbContactInfo",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierId",
                table: "TbAddresses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbContactInfo_SupplierId",
                table: "TbContactInfo",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_TbBankAccounts_ReferenceId",
                table: "TbBankAccounts",
                column: "ReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_TbAddresses_SupplierId",
                table: "TbAddresses",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbAddresses_TbSuppliers_SupplierId",
                table: "TbAddresses",
                column: "SupplierId",
                principalTable: "TbSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbBankAccounts_TbSuppliers_ReferenceId",
                table: "TbBankAccounts",
                column: "ReferenceId",
                principalTable: "TbSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbContactInfo_TbSuppliers_SupplierId",
                table: "TbContactInfo",
                column: "SupplierId",
                principalTable: "TbSuppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
