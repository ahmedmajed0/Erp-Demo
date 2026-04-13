using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterVwCustomersWithBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"  CREATE OR ALTER   view [dbo].[VwCustomersWithBalances] 
            as 
            SELECT 
            c.Id,
            c.OrganizationId,
            c.Name,
            c.ReferenceCode,
            c.Phone,
            c.Email,
            c.IsBusinessCustomer, 
            c.BusinessName,
            c.VATNumber,
            c.WebsiteUrl,
			c.Status,
            c.IsDeleted,
            c.CreatedDateUtc,
            cb.Id AS CustomerBalanceId,
           ISNULL(cb.Balance, 0) AS Balance
            FROM     dbo.TbCustomers c INNER JOIN dbo.TbCustomerBalances cb
		             ON c.Id = cb.CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
