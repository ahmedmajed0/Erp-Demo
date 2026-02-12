using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwOrganizationUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE or alter  VIEW VwOrganizationUsers AS
                SELECT 
                    u.Id AS UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.LastLoginDate,
                    u.UserState,
                    u.CreatedDateUtc, 
                    ou.OrganizationId,
                    r.Id AS RoleId,
                    r.Name AS RoleName
                    FROM     dbo.AspNetUsers AS u INNER JOIN
                            dbo.TbOrganizationUsers AS ou ON u.Id = ou.UserId INNER JOIN
                            dbo.TbOrganizationUserRoles AS our ON ou.UserId = our.UserId INNER JOIN
                            dbo.AspNetRoles AS r ON our.RoleId = r.Id
             ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE or alter  VIEW VwOrganizationUsers AS
                SELECT 
                    u.Id AS UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.LastLoginDate,
                    u.UserState,
                    u.CreatedDateUtc, 
                    ou.OrganizationId,
                    r.Id AS RoleId,
                    r.Name AS RoleName
                FROM dbo.AspNetUsers u 
                INNER JOIN dbo.TbOrganizationUsers ou 
                    ON u.Id = ou.UserId 
                INNER JOIN dbo.TbOrganizationUserRoles our 
                    ON ou.Id = our.OrganizationUserId 
                INNER JOIN dbo.TbOrganizationRoles orgRole 
                    ON our.OrganizationRoleId = orgRole.Id 
                INNER JOIN dbo.AspNetRoles r 
                    ON orgRole.RoleId = r.Id
             ");
        }
    }
}
