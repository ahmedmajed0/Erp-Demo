using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwOrganizationRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create OR ALTER view VwOrganizationRoles as
            SELECT
                r.Id,
                r.Name,
                org.OrganizationId,
                org.IsDeleted,
				org.CreatedDateUtc,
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
                org.IsDeleted,
				org.CreatedDateUtc
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create OR ALTER view VwOrganizationRoles as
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
    }
}
