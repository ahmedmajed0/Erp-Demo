using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class renameTbWarehouseTransfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbTransferItems_TbTransfers_TransferId",
                table: "TbTransferItems");

            migrationBuilder.DropTable(
                name: "TbTransfers");

            migrationBuilder.CreateTable(
                name: "TbWarehouseTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TransferNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbWarehouseTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbWarehouseTransfers_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbWarehouseTransfers_TbWarehouses_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbWarehouseTransfers_TbWarehouses_SourceId",
                        column: x => x.SourceId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_CurrentState",
                table: "TbWarehouseTransfers",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_DestinationId",
                table: "TbWarehouseTransfers",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_OrganizationId",
                table: "TbWarehouseTransfers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_SourceId",
                table: "TbWarehouseTransfers",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbTransferItems_TbWarehouseTransfers_TransferId",
                table: "TbTransferItems",
                column: "TransferId",
                principalTable: "TbWarehouseTransfers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbTransferItems_TbWarehouseTransfers_TransferId",
                table: "TbTransferItems");

            migrationBuilder.DropTable(
                name: "TbWarehouseTransfers");

            migrationBuilder.CreateTable(
                name: "TbTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DestinationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbTransfers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbTransfers_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbTransfers_TbWarehouses_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbTransfers_TbWarehouses_SourceId",
                        column: x => x.SourceId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_CurrentState",
                table: "TbTransfers",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_DestinationId",
                table: "TbTransfers",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_OrganizationId",
                table: "TbTransfers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_SourceId",
                table: "TbTransfers",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbTransferItems_TbTransfers_TransferId",
                table: "TbTransferItems",
                column: "TransferId",
                principalTable: "TbTransfers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
