using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AlterSuppPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbSupplierPaymentVoucherItems");

            migrationBuilder.DropTable(
                name: "TbSupplierPaymentVouchers");

            migrationBuilder.CreateTable(
                name: "TbSupplierPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReferenceCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    PayOldFirst = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSupplierPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbSupplierPayments_TbChartOfAccounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPayments_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPayments_TbSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "TbSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbSupplierPaymenttems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseInvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSupplierPaymenttems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymenttems_TbPurchaseInvoices_PurchaseInvoiceId",
                        column: x => x.PurchaseInvoiceId,
                        principalTable: "TbPurchaseInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymenttems_TbSupplierPayments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "TbSupplierPayments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPayments_AccountId",
                table: "TbSupplierPayments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPayments_OrganizationId_IsDeleted_PaymentDateUtc_ReferenceCode",
                table: "TbSupplierPayments",
                columns: new[] { "OrganizationId", "IsDeleted", "PaymentDateUtc", "ReferenceCode" });

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPayments_OrganizationId_ReferenceCode",
                table: "TbSupplierPayments",
                columns: new[] { "OrganizationId", "ReferenceCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPayments_SupplierId",
                table: "TbSupplierPayments",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymenttems_IsDeleted_PaymentId",
                table: "TbSupplierPaymenttems",
                columns: new[] { "IsDeleted", "PaymentId" });

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymenttems_PaymentId",
                table: "TbSupplierPaymenttems",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymenttems_PurchaseInvoiceId",
                table: "TbSupplierPaymenttems",
                column: "PurchaseInvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbSupplierPaymenttems");

            migrationBuilder.DropTable(
                name: "TbSupplierPayments");

            migrationBuilder.CreateTable(
                name: "TbSupplierPaymentVouchers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    Description = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PayOldFirst = table.Column<bool>(type: "bit", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferenceCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSupplierPaymentVouchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymentVouchers_TbChartOfAccounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymentVouchers_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymentVouchers_TbSuppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "TbSuppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbSupplierPaymentVoucherItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    PurchaseInvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VoucherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSupplierPaymentVoucherItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymentVoucherItems_TbPurchaseInvoices_PurchaseInvoiceId",
                        column: x => x.PurchaseInvoiceId,
                        principalTable: "TbPurchaseInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbSupplierPaymentVoucherItems_TbSupplierPaymentVouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "TbSupplierPaymentVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVoucherItems_PurchaseInvoiceId",
                table: "TbSupplierPaymentVoucherItems",
                column: "PurchaseInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVoucherItems_VoucherId",
                table: "TbSupplierPaymentVoucherItems",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVouchers_AccountId",
                table: "TbSupplierPaymentVouchers",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVouchers_OrganizationId",
                table: "TbSupplierPaymentVouchers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVouchers_SupplierId",
                table: "TbSupplierPaymentVouchers",
                column: "SupplierId");
        }
    }
}
