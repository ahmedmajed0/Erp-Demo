using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class addWarehouseAndInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentQuantity",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "TbProducts");

            migrationBuilder.RenameColumn(
                name: "InitialQuantity",
                table: "TbProducts",
                newName: "ReorderPoint");

            migrationBuilder.AlterColumn<decimal>(
                name: "SalesPrice",
                table: "TbProducts",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<Guid>(
                name: "TaxId",
                table: "TbProducts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "TbInventoryTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostPerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbInventoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbInventoryTransactions_TbProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "TbProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TbTaxes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbTaxes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbWarehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    NameAr = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbWarehouses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbInventories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbInventories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbInventories_TbProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "TbProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbInventories_TbWarehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "TbWarehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TbTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TransferNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbTransfers", x => x.Id);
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

            migrationBuilder.CreateTable(
                name: "TbTransferItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    TransferId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReceivedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CurrentState = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbTransferItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbTransferItems_TbProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "TbProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TbTransferItems_TbTransfers_TransferId",
                        column: x => x.TransferId,
                        principalTable: "TbTransfers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_TaxId",
                table: "TbProducts",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_CurrentState",
                table: "TbInventories",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_ProductId",
                table: "TbInventories",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_WarehouseId",
                table: "TbInventories",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_CurrentState",
                table: "TbInventoryTransactions",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_ProductId",
                table: "TbInventoryTransactions",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_CurrentState",
                table: "TbTaxes",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransferItems_CurrentState",
                table: "TbTransferItems",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransferItems_ProductId",
                table: "TbTransferItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransferItems_TransferId",
                table: "TbTransferItems",
                column: "TransferId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_CurrentState",
                table: "TbTransfers",
                column: "CurrentState");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_DestinationId",
                table: "TbTransfers",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbTransfers_SourceId",
                table: "TbTransfers",
                column: "SourceId");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_CurrentState",
                table: "TbWarehouses",
                column: "CurrentState");

            migrationBuilder.AddForeignKey(
                name: "FK_TbProducts_TbTaxes_TaxId",
                table: "TbProducts",
                column: "TaxId",
                principalTable: "TbTaxes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbProducts_TbTaxes_TaxId",
                table: "TbProducts");

            migrationBuilder.DropTable(
                name: "TbInventories");

            migrationBuilder.DropTable(
                name: "TbInventoryTransactions");

            migrationBuilder.DropTable(
                name: "TbTaxes");

            migrationBuilder.DropTable(
                name: "TbTransferItems");

            migrationBuilder.DropTable(
                name: "TbTransfers");

            migrationBuilder.DropTable(
                name: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_TaxId",
                table: "TbProducts");

            migrationBuilder.DropColumn(
                name: "TaxId",
                table: "TbProducts");

            migrationBuilder.RenameColumn(
                name: "ReorderPoint",
                table: "TbProducts",
                newName: "InitialQuantity");

            migrationBuilder.AlterColumn<decimal>(
                name: "SalesPrice",
                table: "TbProducts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentQuantity",
                table: "TbProducts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "TbProducts",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }
    }
}
