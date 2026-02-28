using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class removeIsDeletedDefaultIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransfers_IsDeleted",
                table: "TbWarehouseTransfers");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouseTransferItems_IsDeleted",
                table: "TbWarehouseTransferItems");

            migrationBuilder.DropIndex(
                name: "IX_TbWarehouses_IsDeleted",
                table: "TbWarehouses");

            migrationBuilder.DropIndex(
                name: "IX_TbUnits_IsDeleted",
                table: "TbUnits");

            migrationBuilder.DropIndex(
                name: "IX_TbTaxes_IsDeleted",
                table: "TbTaxes");

            migrationBuilder.DropIndex(
                name: "IX_TbSuppliers_IsDeleted",
                table: "TbSuppliers");

            migrationBuilder.DropIndex(
                name: "IX_TbSupplierPaymentVouchers_IsDeleted",
                table: "TbSupplierPaymentVouchers");

            migrationBuilder.DropIndex(
                name: "IX_TbSupplierPaymentVoucherItems_IsDeleted",
                table: "TbSupplierPaymentVoucherItems");

            migrationBuilder.DropIndex(
                name: "IX_TbSupplierBalances_IsDeleted",
                table: "TbSupplierBalances");

            migrationBuilder.DropIndex(
                name: "IX_TbSubscriptions_IsDeleted",
                table: "TbSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_TbSettings_IsDeleted",
                table: "TbSettings");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturnUsages_IsDeleted",
                table: "TbSalesReturnUsages");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturns_IsDeleted",
                table: "TbSalesReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesReturnItems_IsDeleted",
                table: "TbSalesReturnItems");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesQuotes_IsDeleted",
                table: "TbSalesQuotes");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesQuoteItems_IsDeleted",
                table: "TbSalesQuoteItems");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoices_IsDeleted",
                table: "TbSalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbSalesInvoiceItems_IsDeleted",
                table: "TbSalesInvoiceItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturnUsages_IsDeleted",
                table: "TbPurchaseReturnUsages");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturns_IsDeleted",
                table: "TbPurchaseReturns");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseReturnItems_IsDeleted",
                table: "TbPurchaseReturnItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrders_IsDeleted",
                table: "TbPurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseOrderItems_IsDeleted",
                table: "TbPurchaseOrderItems");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoices_IsDeleted",
                table: "TbPurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_TbPurchaseInvoiceItems_IsDeleted",
                table: "TbPurchaseInvoiceItems");

            migrationBuilder.DropIndex(
                name: "IX_TbProducts_IsDeleted",
                table: "TbProducts");

            migrationBuilder.DropIndex(
                name: "IX_TbPlans_IsDeleted",
                table: "TbPlans");

            migrationBuilder.DropIndex(
                name: "IX_TbplanFields_IsDeleted",
                table: "TbplanFields");

            migrationBuilder.DropIndex(
                name: "IX_TbPaymentTerms_IsDeleted",
                table: "TbPaymentTerms");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationUsers_IsDeleted",
                table: "TbOrganizationUsers");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationUserRoles_IsDeleted",
                table: "TbOrganizationUserRoles");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSizes_IsDeleted",
                table: "TbOrganizationSizes");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationSectors_IsDeleted",
                table: "TbOrganizationSectors");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizations_IsDeleted",
                table: "TbOrganizations");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationRoles_IsDeleted",
                table: "TbOrganizationRoles");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationCurrencies_IsDeleted",
                table: "TbOrganizationCurrencies");

            migrationBuilder.DropIndex(
                name: "IX_TbOrganizationAccountingSettings_IsDeleted",
                table: "TbOrganizationAccountingSettings");

            migrationBuilder.DropIndex(
                name: "IX_TbJournalEntryLines_IsDeleted",
                table: "TbJournalEntryLines");

            migrationBuilder.DropIndex(
                name: "IX_TbJournalEntries_IsDeleted",
                table: "TbJournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryTransactions_IsDeleted",
                table: "TbInventoryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryCounts_IsDeleted",
                table: "TbInventoryCounts");

            migrationBuilder.DropIndex(
                name: "IX_TbInventoryCountDetails_IsDeleted",
                table: "TbInventoryCountDetails");

            migrationBuilder.DropIndex(
                name: "IX_TbInventories_IsDeleted",
                table: "TbInventories");

            migrationBuilder.DropIndex(
                name: "IX_TbCustomers_IsDeleted",
                table: "TbCustomers");

            migrationBuilder.DropIndex(
                name: "IX_TbCustomerPaymentVouchers_IsDeleted",
                table: "TbCustomerPaymentVouchers");

            migrationBuilder.DropIndex(
                name: "IX_TbCustomerPaymentVoucherItems_IsDeleted",
                table: "TbCustomerPaymentVoucherItems");

            migrationBuilder.DropIndex(
                name: "IX_TbCustomerBalances_IsDeleted",
                table: "TbCustomerBalances");

            migrationBuilder.DropIndex(
                name: "IX_TbCurrencies_IsDeleted",
                table: "TbCurrencies");

            migrationBuilder.DropIndex(
                name: "IX_TbCountries_IsDeleted",
                table: "TbCountries");

            migrationBuilder.DropIndex(
                name: "IX_TbContactInfo_IsDeleted",
                table: "TbContactInfo");

            migrationBuilder.DropIndex(
                name: "IX_TbClients_IsDeleted",
                table: "TbClients");

            migrationBuilder.DropIndex(
                name: "IX_TbChartOfAccounts_IsDeleted",
                table: "TbChartOfAccounts");

            migrationBuilder.DropIndex(
                name: "IX_TbCategories_IsDeleted",
                table: "TbCategories");

            migrationBuilder.DropIndex(
                name: "IX_TbBranchs_IsDeleted",
                table: "TbBranchs");

            migrationBuilder.DropIndex(
                name: "IX_TbBankAccounts_IsDeleted",
                table: "TbBankAccounts");

            migrationBuilder.DropIndex(
                name: "IX_TbAttachments_IsDeleted",
                table: "TbAttachments");

            migrationBuilder.DropIndex(
                name: "IX_TbAddresses_IsDeleted",
                table: "TbAddresses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransfers_IsDeleted",
                table: "TbWarehouseTransfers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouseTransferItems_IsDeleted",
                table: "TbWarehouseTransferItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbWarehouses_IsDeleted",
                table: "TbWarehouses",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbUnits_IsDeleted",
                table: "TbUnits",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbTaxes_IsDeleted",
                table: "TbTaxes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSuppliers_IsDeleted",
                table: "TbSuppliers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVouchers_IsDeleted",
                table: "TbSupplierPaymentVouchers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierPaymentVoucherItems_IsDeleted",
                table: "TbSupplierPaymentVoucherItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSupplierBalances_IsDeleted",
                table: "TbSupplierBalances",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSubscriptions_IsDeleted",
                table: "TbSubscriptions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSettings_IsDeleted",
                table: "TbSettings",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturnUsages_IsDeleted",
                table: "TbSalesReturnUsages",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturns_IsDeleted",
                table: "TbSalesReturns",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesReturnItems_IsDeleted",
                table: "TbSalesReturnItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesQuotes_IsDeleted",
                table: "TbSalesQuotes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesQuoteItems_IsDeleted",
                table: "TbSalesQuoteItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoices_IsDeleted",
                table: "TbSalesInvoices",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbSalesInvoiceItems_IsDeleted",
                table: "TbSalesInvoiceItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturnUsages_IsDeleted",
                table: "TbPurchaseReturnUsages",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturns_IsDeleted",
                table: "TbPurchaseReturns",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseReturnItems_IsDeleted",
                table: "TbPurchaseReturnItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrders_IsDeleted",
                table: "TbPurchaseOrders",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseOrderItems_IsDeleted",
                table: "TbPurchaseOrderItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoices_IsDeleted",
                table: "TbPurchaseInvoices",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPurchaseInvoiceItems_IsDeleted",
                table: "TbPurchaseInvoiceItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbProducts_IsDeleted",
                table: "TbProducts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPlans_IsDeleted",
                table: "TbPlans",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbplanFields_IsDeleted",
                table: "TbplanFields",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbPaymentTerms_IsDeleted",
                table: "TbPaymentTerms",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationUsers_IsDeleted",
                table: "TbOrganizationUsers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationUserRoles_IsDeleted",
                table: "TbOrganizationUserRoles",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSizes_IsDeleted",
                table: "TbOrganizationSizes",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationSectors_IsDeleted",
                table: "TbOrganizationSectors",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizations_IsDeleted",
                table: "TbOrganizations",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationRoles_IsDeleted",
                table: "TbOrganizationRoles",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationCurrencies_IsDeleted",
                table: "TbOrganizationCurrencies",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrganizationAccountingSettings_IsDeleted",
                table: "TbOrganizationAccountingSettings",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbJournalEntryLines_IsDeleted",
                table: "TbJournalEntryLines",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbJournalEntries_IsDeleted",
                table: "TbJournalEntries",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryTransactions_IsDeleted",
                table: "TbInventoryTransactions",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCounts_IsDeleted",
                table: "TbInventoryCounts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventoryCountDetails_IsDeleted",
                table: "TbInventoryCountDetails",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbInventories_IsDeleted",
                table: "TbInventories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomers_IsDeleted",
                table: "TbCustomers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVouchers_IsDeleted",
                table: "TbCustomerPaymentVouchers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerPaymentVoucherItems_IsDeleted",
                table: "TbCustomerPaymentVoucherItems",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerBalances_IsDeleted",
                table: "TbCustomerBalances",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCurrencies_IsDeleted",
                table: "TbCurrencies",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCountries_IsDeleted",
                table: "TbCountries",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbContactInfo_IsDeleted",
                table: "TbContactInfo",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbClients_IsDeleted",
                table: "TbClients",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbChartOfAccounts_IsDeleted",
                table: "TbChartOfAccounts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbCategories_IsDeleted",
                table: "TbCategories",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbBranchs_IsDeleted",
                table: "TbBranchs",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbBankAccounts_IsDeleted",
                table: "TbBankAccounts",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbAttachments_IsDeleted",
                table: "TbAttachments",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_TbAddresses_IsDeleted",
                table: "TbAddresses",
                column: "IsDeleted");
        }
    }
}
