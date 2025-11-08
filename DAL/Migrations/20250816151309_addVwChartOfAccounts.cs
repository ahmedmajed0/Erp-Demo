using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addVwChartOfAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwChartOfAccounts as
            SELECT  c.Id,
                    c.OrganizationId,
                    c.Code, c.ParentId,
                    c.NameAr,
                    c.NameEn,
                    c.AccountNature,
                    c.CurrentState,
                    c.AccountCategory,
                    c.AccountStatus ,
                    c.CreatedDateUtc,
                    p.Code as ParentCode,
                    p.NameAr as ParentNameAr,
                    p.NameEn as ParentNameEn
            FROM     dbo.TbChartOfAccounts as  c left join dbo.TbChartOfAccounts as p
            on c.ParentId = p.Id");
                    }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW VwChartOfAccounts;");
        }
    }
}
