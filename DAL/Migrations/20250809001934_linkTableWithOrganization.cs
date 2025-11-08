using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class linkTableWithOrganization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbBranchs_TbOrganizations_OrganizationId",
                table: "TbBranchs");

            migrationBuilder.DropForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbOrganizations_OrganizationId",
                table: "TbProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "TbWarehouses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "TbTransfers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "TbTaxes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "TbInventories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_OrganizationId",
                table: "TbWarehouses",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_OrganizationId",
                table: "TbTransfers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_OrganizationId",
                table: "TbTaxes",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_OrganizationId",
                table: "TbInventories",
                column: "OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbBranchs_TbOrganizations_OrganizationId",
                table: "TbBranchs",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbInventories_TbOrganizations_OrganizationId",
                table: "TbInventories",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbOrganizations_OrganizationId",
                table: "TbProducts",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbTaxes_TbOrganizations_OrganizationId",
                table: "TbTaxes",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbTransfers_TbOrganizations_OrganizationId",
                table: "TbTransfers",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbWarehouses_TbOrganizations_OrganizationId",
                table: "TbWarehouses",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbBranchs_TbOrganizations_OrganizationId",
                table: "TbBranchs");

            migrationBuilder.DropForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_TbInventories_TbOrganizations_OrganizationId",
                table: "TbInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbOrganizations_OrganizationId",
                table: "TbProducts");

            migrationBuilder.DropForeignKey(
                name: "FK_TbTaxes_TbOrganizations_OrganizationId",
                table: "TbTaxes");

            migrationBuilder.DropForeignKey(
                name: "FK_TbTransfers_TbOrganizations_OrganizationId",
                table: "TbTransfers");

            migrationBuilder.DropForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_TbWarehouses_TbOrganizations_OrganizationId",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouses_OrganizationId",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbTransfers_OrganizationId",
                table: "TbTransfers");

            migrationBuilder.DropIndex(
                name: "IX_TbTaxes_OrganizationId",
                table: "TbTaxes");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_OrganizationId",
                table: "TbInventories");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "TbWarehouses");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "TbTransfers");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "TbTaxes");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "TbInventories");

            migrationBuilder.AddForeignKey(
                name: "FK_TbBranchs_TbOrganizations_OrganizationId",
                table: "TbBranchs",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbCategories_TbOrganizations_OrganizationId",
                table: "TbCategories",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbOrganizations_OrganizationId",
                table: "TbProducts",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbUnits_TbOrganizations_OrganizationId",
                table: "TbUnits",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id");
        }
    }
}
