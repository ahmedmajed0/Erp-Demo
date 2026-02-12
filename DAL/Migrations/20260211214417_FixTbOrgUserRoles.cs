using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixTbOrgUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizationRoles_OrganizationRoleId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizationUsers_OrganizationUserId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.RenameColumn(
                name: "OrganizationUserId",
                table: "TbOrganizationUserRoles",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "OrganizationRoleId",
                table: "TbOrganizationUserRoles",
                newName: "RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationUserRoles_OrganizationUserId",
                table: "TbOrganizationUserRoles",
                newName: "IX_TbOrganizationUserRoles_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationUserRoles_OrganizationRoleId",
                table: "TbOrganizationUserRoles",
                newName: "IX_TbOrganizationUserRoles_RoleId");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "TbOrganizationUserRoles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationUserRoles_OrganizationId",
                table: "TbOrganizationUserRoles",
                column: "OrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationUserRoles_AspNetRoles_RoleId",
                table: "TbOrganizationUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationUserRoles_AspNetUsers_UserId",
                table: "TbOrganizationUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizations_OrganizationId",
                table: "TbOrganizationUserRoles",
                column: "OrganizationId",
                principalTable: "TbOrganizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationUserRoles_AspNetRoles_RoleId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationUserRoles_AspNetUsers_UserId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizations_OrganizationId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationUserRoles_OrganizationId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "TbOrganizationUserRoles");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "TbOrganizationUserRoles",
                newName: "OrganizationUserId");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "TbOrganizationUserRoles",
                newName: "OrganizationRoleId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationUserRoles_UserId",
                table: "TbOrganizationUserRoles",
                newName: "IX_TbOrganizationUserRoles_OrganizationUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TbOrganizationUserRoles_RoleId",
                table: "TbOrganizationUserRoles",
                newName: "IX_TbOrganizationUserRoles_OrganizationRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizationRoles_OrganizationRoleId",
                table: "TbOrganizationUserRoles",
                column: "OrganizationRoleId",
                principalTable: "TbOrganizationRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TbOrganizationUserRoles_TbOrganizationUsers_OrganizationUserId",
                table: "TbOrganizationUserRoles",
                column: "OrganizationUserId",
                principalTable: "TbOrganizationUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
