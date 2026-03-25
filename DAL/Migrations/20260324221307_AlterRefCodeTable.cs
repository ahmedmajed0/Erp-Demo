using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterRefCodeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbReferenceCodeSequences_OrganizationId_Type",
                table: "TbReferenceCodeSequences");

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "TbReferenceCodeSequences",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceCodeSequence_Org_Type_Year",
                table: "TbReferenceCodeSequences",
                columns: new[] { "OrganizationId", "Type", "Year" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ReferenceCodeSequence_Org_Type_Year",
                table: "TbReferenceCodeSequences");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "TbReferenceCodeSequences");

            migrationBuilder.CreateIndex(
                name: "IX_TbReferenceCodeSequences_OrganizationId_Type",
                table: "TbReferenceCodeSequences",
                columns: new[] { "OrganizationId", "Type" },
                unique: true);
        }
    }
}
