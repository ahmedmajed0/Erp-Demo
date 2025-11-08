using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateVwWarehouseTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Create view VwWarehouseTransfers   as
            select
            wt.Id as TransferId,
            wt.OrganizationId,
            wt.TransferNumber,
            wt.TransferDateUTC,
            wt.IsDeleted,
            wt.Status,
            wt.CreatedDateUtc,
            src.Id as SourceId,
            src.NameAr as SourceNameAr,
            src.NameEn as SourceNameEn,
            Dest.Id as DestinationId,
            dest.NameAr as DestinationNameAr,
            dest.NameEn as DestinationNameEn,
            u.Email as CreatedByEmail
            from TbWarehouseTransfers wt join
            TbWarehouses src on src.Id = wt.SourceId join
            TbWarehouses dest on dest.Id = wt.DestinationId join
            AspNetUsers u on wt.CreatedBy =  u.Id
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop view VwWarehouseTransfers");
        }
    }
}
