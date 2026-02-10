using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwOrganizationRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwOrganizationRoles as
            SELECT
                r.Id,
                r.Name,
                org.OrganizationId,
                org.IsDeleted,
                COUNT(ur.OrganizationUserId) AS UsersCount
            FROM dbo.AspNetRoles r
            INNER JOIN dbo.TbOrganizationRoles org
                ON r.Id = org.RoleId
            LEFT JOIN dbo.TbOrganizationUserRoles ur
                ON org.Id = ur.OrganizationRoleId
                AND ur.IsDeleted = 0
            GROUP BY 
                r.Id,
                r.Name,
                org.OrganizationId,
                org.IsDeleted
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwOrganizationRoles");
        }
    }
}
