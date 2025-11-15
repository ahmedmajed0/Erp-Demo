using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addInventoryCountTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbInventoryCounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GainAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LossAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbInventoryCounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbInventoryCounts_TbChartOfAccounts_GainAccountId",
                        column: x => x.GainAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbInventoryCounts_TbChartOfAccounts_LossAccountId",
                        column: x => x.LossAccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbInventoryCounts_TbWarehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbInventoryCountDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryCountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystemQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbInventoryCountDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbInventoryCountDetails_TbInventoryCounts_InventoryCountId",
                        column: x => x.InventoryCountId,
                        principalTable: "TbInventoryCounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbInventoryCountDetails_TbProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "TbProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCountDetails_InventoryCountId",
                table: "TbInventoryCountDetails",
                column: "InventoryCountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCountDetails_IsDeleted",
                table: "TbInventoryCountDetails",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCountDetails_ProductId",
                table: "TbInventoryCountDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCounts_GainAccountId",
                table: "TbInventoryCounts",
                column: "GainAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCounts_IsDeleted",
                table: "TbInventoryCounts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCounts_LossAccountId",
                table: "TbInventoryCounts",
                column: "LossAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCounts_WarehouseId",
                table: "TbInventoryCounts",
                column: "WarehouseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbInventoryCountDetails");

            migrationBuilder.DropTable(
                name: "TbInventoryCounts");
        }
    }
}
