using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwSupplierWithBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwSupplierWithBalances as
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
		             where s.IsDeleted = 0
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view VwSupplierWithBalances");
        }
    }
}
