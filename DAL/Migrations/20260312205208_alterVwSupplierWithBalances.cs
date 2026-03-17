using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class alterVwSupplierWithBalances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwSupplierWithBalances] as
            SELECT 
                s.Id, 
                s.OrganizationId, 
                s.Name, 
                s.ReferenceCode, 
                s.Phone, 
                s.Email, 
                s.BusinessName, 
                s.VATNumber, 
                s.WebsiteURL, 
                s.IsDeleted, 
                s.CreatedDateUtc, 
                ISNULL(sb.Balance, 0) AS Balance
            FROM dbo.TbSuppliers AS s 
            LEFT JOIN dbo.TbSupplierBalances AS sb ON s.Id = sb.SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   view [dbo].[VwSupplierWithBalances] as
            SELECT 
            s.Id,
            s.OrganizationId,
            s.Name,
            s.ReferenceCode,
            s.Phone,
            s.Email,
            s.BusinessName,
            s.VATNumber,
            s.WebsiteUrl,
            s.IsDeleted,
            s.CreatedDateUtc,
            sb.Id AS SupplierBalanceId,
            sb.Balance
            FROM     dbo.TbSuppliers s INNER JOIN dbo.TbSupplierBalances sb
		             ON s.Id = sb.SupplierId
		             where s.IsDeleted = 0");
        }
    }
}
