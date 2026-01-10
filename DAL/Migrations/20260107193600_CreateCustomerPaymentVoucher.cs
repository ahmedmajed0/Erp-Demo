using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateCustomerPaymentVoucher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbCustomerPaymentVouchers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReferenceCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_TbCustomerPaymentVouchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbCustomerPaymentVouchers_TbChartOfAccounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "TbChartOfAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbCustomerPaymentVouchers_TbCustomers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "TbCustomers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbCustomerPaymentVouchers_TbOrganizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "TbOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbCustomerPaymentVoucherItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    VoucherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SalesInvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDateUtc = table.Column<DateTime>(type: "datetime2(2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCustomerPaymentVoucherItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbCustomerPaymentVoucherItems_TbCustomerPaymentVouchers_VoucherId",
                        column: x => x.VoucherId,
                        principalTable: "TbCustomerPaymentVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbCustomerPaymentVoucherItems_TbSalesInvoices_SalesInvoiceId",
                        column: x => x.SalesInvoiceId,
                        principalTable: "TbSalesInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVoucherItems_IsDeleted",
                table: "TbCustomerPaymentVoucherItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVoucherItems_SalesInvoiceId",
                table: "TbCustomerPaymentVoucherItems",
                column: "SalesInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVoucherItems_VoucherId",
                table: "TbCustomerPaymentVoucherItems",
                column: "VoucherId");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVouchers_AccountId",
                table: "TbCustomerPaymentVouchers",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVouchers_CustomerId",
                table: "TbCustomerPaymentVouchers",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVouchers_IsDeleted",
                table: "TbCustomerPaymentVouchers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVouchers_OrganizationId",
                table: "TbCustomerPaymentVouchers",
                column: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbCustomerPaymentVoucherItems");

            migrationBuilder.DropTable(
                name: "TbCustomerPaymentVouchers");
        }
    }
}
