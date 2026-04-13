using Domains.Entities;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Attachment;
using Domains.Entities.Base;
using Domains.Entities.Category;
using Domains.Entities.CommonEntities;
using Domains.Entities.Currency;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Organization;
using Domains.Entities.Package;
using Domains.Entities.PaymentTerm;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Purchase.SupplierPayment;
using Domains.Entities.ReferenceCodeSequence;
using Domains.Entities.Sales.Customer;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Sales.SalesQuote;
using Domains.Entities.Sales.SalesReturn;
using Domains.Entities.Settings;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Domains.Identity;
using Domains.Procedures.Customer;
using Domains.Procedures.Inventory;
using Domains.Procedures.Product;
using Domains.Procedures.Reports.Financial.BalanceSheet;
using Domains.Procedures.Reports.Financial.ProfitAndLoss;
using Domains.Procedures.Reports.Financial.TrialBalance;
using Domains.Procedures.Reports.Operational.Customer;
using Domains.Procedures.Reports.Operational.Purchase;
using Domains.Procedures.Reports.Operational.Sales;
using Domains.Procedures.Reports.Operational.Stock;
using Domains.Procedures.Reports.Operational.Supplier;
using Domains.Procedures.Supplier;
using Domains.Views.Accounting.ChartOfAccount;
using Domains.Views.Accounting.JournalEntry;
using Domains.Views.CustomerPaymentVoucher;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Organization;
using Domains.Views.Product;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
using Domains.Views.Purchase.PurchaseReturn;
using Domains.Views.Purchase.Supplier;
using Domains.Views.Purchase.SupplierPayment;
using Domains.Views.Reports.Operational.Stock;
using Domains.Views.Sales.Customer;
using Domains.Views.Sales.SalesInvoice;
using Domains.Views.Sales.SalesQuote;
using Domains.Views.Sales.SalesReturn;
using Domains.Views.Warehouse;
using Domains.Views.Warehouse.WarehouseTransfer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.ApplicationContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TbTax> TbTaxes { get; set; }
        public virtual DbSet<TbUnit> TbUnits { get; set; }
        public virtual DbSet<TbPlan> TbPlans { get; set; }
        public virtual DbSet<TbClient> TbClients { get; set; }

        public virtual DbSet<TbCurrency> TbCurrencies { get; set; }
        public virtual DbSet<TbOrganizationCurrency> TbOrganizationCurrencies { get; set; }
        public virtual DbSet<TbBankAccount> TbBankAccounts { get; set; }
        public virtual DbSet<TbAddress> TbAddresses { get; set; }
        public virtual DbSet<TbContactInfo> TbContactInfo { get; set; }
        public virtual DbSet<TbSupplier> TbSuppliers { get; set; }

        public virtual DbSet<TbBranch> TbBranchs { get; set; }
        public virtual DbSet<TbSetting> TbSettings { get; set; }
        public virtual DbSet<TbProduct> TbProducts { get; set; }
        public virtual DbSet<TbCountry> TbCountries { get; set; }
        public virtual DbSet<TbWarehouseTransfer> TbWarehouseTransfers { get; set; }
        public virtual DbSet<TbCategory> TbCategories { get; set; }
        public virtual DbSet<TbPlanField> TbplanFields { get; set; }
        public virtual DbSet<TbWarehouse> TbWarehouses { get; set; }
        public virtual DbSet<TbPaymentTerm> TbPaymentTerms { get; set; }
        public virtual DbSet<TbInventory> TbInventories { get; set; }
        public virtual DbSet<TbSubscription> TbSubscriptions { get; set; }
        public virtual DbSet<TbOrganization> TbOrganizations { get; set; }
        public virtual DbSet<TbWarehouseTransferItem> TbWarehouseTransferItems { get; set; }
        public virtual DbSet<TbChartOfAccount> TbChartOfAccounts { get; set; }
        public virtual DbSet<TbJournalEntry> TbJournalEntries { get; set; }
        public virtual DbSet<TbJournalEntryLine> TbJournalEntryLines { get; set; }
        public virtual DbSet<TbOrganizationAccountingSetting> TbOrganizationAccountingSettings { get; set; }
        public virtual DbSet<TbOrganizationSize> TbOrganizationSizes { get; set; }
        public virtual DbSet<TbOrganizationSector> TbOrganizationSectors { get; set; }
        public virtual DbSet<TbInventoryTransaction> TbInventoryTransactions { get; set; }
        public virtual DbSet<TbInventoryCount> TbInventoryCounts { get; set; }
        public virtual DbSet<TbInventoryCountDetail> TbInventoryCountDetails { get; set; }
        public virtual DbSet<TbPurchaseInvoice> TbPurchaseInvoices { get; set; }
        public virtual DbSet<TbPurchaseInvoiceItem> TbPurchaseInvoiceItems { get; set; }
        public virtual DbSet<TbPurchaseReturn> TbPurchaseReturns { get; set; }
        public virtual DbSet<TbPurchaseReturnItem> TbPurchaseReturnItems { get; set; }
        public virtual DbSet<TbPurchaseOrder> TbPurchaseOrders { get; set; }
        public virtual DbSet<TbPurchaseOrderItem> TbPurchaseOrderItems { get; set; }
        public virtual DbSet<TbPurchaseReturnUsage> TbPurchaseReturnUsages { get; set; }
        public virtual DbSet<TbAttachment> TbAttachments { get; set; }
        public virtual DbSet<TbSupplierPayment> TbSupplierPayments { get; set; }
        public virtual DbSet<TbSupplierPaymentItem> TbSupplierPaymentItems { get; set; }
        public virtual DbSet<TbCustomerBalance> TbCustomerBalances { get; set; }
        public virtual DbSet<TbSupplierBalance> TbSupplierBalances { get; set; }
        public virtual DbSet<TbReferenceCodeSequence> TbReferenceCodeSequences { get; set; }

        //Sales
        public virtual DbSet<TbCustomer> TbCustomers { get; set; }
        public virtual DbSet<TbSalesInvoice> TbSalesInvoices { get; set; }
        public virtual DbSet<TbSalesInvoiceItem> TbSalesInvoiceItems { get; set; }
        public virtual DbSet<TbSalesQuote> TbSalesQuotes { get; set; }
        public virtual DbSet<TbSalesQuoteItem> TbSalesQuoteItems { get; set; }
        public virtual DbSet<TbCustomerPaymentVoucher> TbCustomerPaymentVouchers { get; set; }
        public virtual DbSet<TbCustomerPaymentVoucherItem> TbCustomerPaymentVoucherItems { get; set; }
        public virtual DbSet<TbSalesReturn> TbSalesReturns { get; set; }
        public virtual DbSet<TbSalesReturnItem> TbSalesReturnItems { get; set; }
        public virtual DbSet<TbSalesReturnUsage> TbSalesReturnUsages { get; set; }
        public virtual DbSet<TbOrganizationRole> TbOrganizationRoles { get; set; }
        public virtual DbSet<TbOrganizationUser> TbOrganizationUsers { get; set; }
        public virtual DbSet<TbOrganizationUserRole> TbOrganizationUserRoles { get; set; }
        



        //Views
        public virtual DbSet<VwProduct> VwProducts { get; set; }
        public virtual DbSet<VwInventoryCount> VwInventoryCounts { get; set; }
        public virtual DbSet<VwInventoryTransaction> VwInventoryTransactions { get; set; }
        public virtual DbSet<VwWarehouseInventory> VwWarehouseInventories { get; set; }
        public virtual DbSet<VwChartOfAccount> VwChartOfAccounts { get; set; }
        public virtual DbSet<VwWarehouseTransfer> VwWarehouseTransfers { get; set; }
        public virtual DbSet<VwInventoryProduct> VwInventoryProducts { get; set; }
        public virtual DbSet<VwInventoryCountDetail> VwInventoryCountDetails { get; set; }
        public virtual DbSet<VwSupplierPaymentDetail> VwSupplierPaymentDetails { get; set; }
        public virtual DbSet<VwSupplierPayment> VwSupplierPayments { get; set; }
        public virtual DbSet<VwPurchaseInvoiceDetail> VwPurchaseInvoiceDetails { get; set; }
        public virtual DbSet<VwPurchaseOrderDetail> VwPurchaseOrderDetails { get; set; }
        public virtual DbSet<VwPurchaseReturnDetail> VwPurchaseReturnDetails { get; set; }
        public virtual DbSet<VwSalesQuoteDetail> VwSalesQuoteDetails { get; set; }
        public virtual DbSet<VwSalesInvoiceDetail> VwSalesInvoiceDetails { get; set; }
        public virtual DbSet<VwCustomerPaymentDetail> VwCustomerPaymentDetails { get; set; }
        public virtual DbSet<VwCustomerPayment> VwCustomerPayments { get; set; }
        public virtual DbSet<VwSalesReturnDetail> VwSalesReturnDetails { get; set; }
        public virtual DbSet<VwJournalEntry> VwJournalEntries { get; set; }
        public virtual DbSet<VwCustomersWithBalance> VwCustomersWithBalances { get; set; }
        public virtual DbSet<VwSupplierWithBalance> VwSupplierWithBalances { get; set; }
        public virtual DbSet<VwOrganizationRole> VwOrganizationRoles { get; set; }
        public virtual DbSet<VwOrganizationUser> VwOrganizationUsers { get; set; }
        public virtual DbSet<VwStockReportKPI> VwStockReportKPIs { get; set; }



        //Stored Procedure

        public virtual DbSet<SpGetInventoryTransaction> SpGetInventoryTransactions { get; set; }
        public virtual DbSet<SpGetCustomerFinancialSummary> SpGetCustomerFinancialSummary { get; set; }
        public virtual DbSet<SpSupplierFinancialSummary> SpSupplierFinancialSummary { get; set; }
        public virtual DbSet<SpGetProduct> SpGetProducts { get; set; }
        public virtual DbSet<SpStockReport> SpStockReport { get; set; }
        public virtual DbSet<SpSalesDashboardKpi> SpSalesDashboardKpis { get; set; }
        public virtual DbSet<SpSalesTrendChart> SpSalesTrendCharts { get; set; }
        public virtual DbSet<SpTopBuyingCustomer> SpTopBuyingCustomers { get; set; }
        public virtual DbSet<SpTopSellingProduct> SpTopSellingProducts { get; set; }
        public virtual DbSet<SpPurchaseDashboardKpi> SpPurchaseDashboardKpis { get; set; }
        public virtual DbSet<SpPurchaseTrendChart> SpPurchaseTrendCharts { get; set; }
        public virtual DbSet<SpTopReturnedProductsBySupplier> SpTopReturnedProductsBySuppliers { get; set; }
        public virtual DbSet<SpCustomerBalanceReport> SpCustomerBalanceReports { get; set; }
        public virtual DbSet<SpCustomerBalanceReportKpi> SpCustomerBalanceReportKpis { get; set; }
        public virtual DbSet<SpSupplierBalanceReport> SpSupplierBalanceReports { get; set; }
        public virtual DbSet<SpSupplierBalanceReportKpi> SpSupplierBalanceReportKpis { get; set; }
        public virtual DbSet<SpProfitAndLossStatement> SpProfitAndLossStatements { get; set; }
        public virtual DbSet<SpBalanceSheet> SpBalanceSheets { get; set; }
        public virtual DbSet<SpTrialBalance> SpTrialBalances { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply default NEWID() for all entities inheriting from BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    // Auto-generate NEWID() in SQL Server
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.Id))
                        .HasDefaultValueSql("NEWID()") // SQL Server default
                        .ValueGeneratedOnAdd();

                    // Optional: Configure other common BaseEntity properties
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.CreatedDateUtc))
                        .HasDefaultValueSql("GETUTCDATE()")
                        .HasColumnType("datetime2(2)"); // Auto-set creation time in DB

                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.UpdatedDateUtc))
                        .HasColumnType("datetime2(2)")
                        .IsRequired(false); // Auto-set creation time in DB

                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.IsDeleted))
                        .HasDefaultValue(0);

                }
            }


            modelBuilder.Entity<TbClient>(entity =>
            {

                entity.HasOne(a => a.ApplicationUser)
                      .WithMany( a => a.Clients)
                      .HasForeignKey(uc => uc.ApplicationUserId);

            });

            modelBuilder.Entity<TbOrganizationRole>(entity =>
            {

                entity.HasOne(a => a.ApplicationRole)
                      .WithMany(a => a.OrganizationRoles)
                      .HasForeignKey(uc => uc.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.OrganizationRoles)
                      .HasForeignKey(uc => uc.OrganizationId);

            });

            modelBuilder.Entity<TbReferenceCodeSequence>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.ReferenceCodeSequences)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasIndex(e => new { e.OrganizationId, e.Type, e.Year })
                          .IsUnique()
                          .HasDatabaseName("IX_ReferenceCodeSequence_Org_Type_Year");
            });
            

            modelBuilder.Entity<TbOrganizationUser>(entity =>
            {

                entity.HasOne(a => a.ApplicationUser)
                      .WithMany(a => a.OrganizationUsers)
                      .HasForeignKey(uc => uc.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.OrganizationUsers)
                      .HasForeignKey(uc => uc.OrganizationId);

            });


            modelBuilder.Entity<TbOrganizationUserRole>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.OrganizationUserRoles)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasOne(a => a.ApplicationUser)
                      .WithMany(a => a.OrganizationUserRoles)
                      .HasForeignKey(uc => uc.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.ApplicationRole)
                      .WithMany(a => a.OrganizationUserRoles)
                      .HasForeignKey(uc => uc.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            


            modelBuilder.Entity<TbOrganizationAccountingSetting>(entity =>
            {

                entity.HasKey(e => e.Id);


                entity.HasOne(s => s.Organization)
                       .WithOne(o => o.OrganizationAccountingSetting)
                       .HasForeignKey<TbOrganizationAccountingSetting>(s => s.OrganizationId)
                       .OnDelete(DeleteBehavior.Cascade);


                entity.HasIndex(e => e.OrganizationId)
                       .IsUnique(); 

                entity.HasOne(s => s.CashAccount)
                       .WithMany()
                       .HasForeignKey(s => s.CashAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.InventoryAccount)
                       .WithMany()
                       .HasForeignKey(s => s.InventoryAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.AccountsReceivable)
                       .WithMany()
                       .HasForeignKey(s => s.AccountsReceivableId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.AccountsPayable)
                       .WithMany()
                       .HasForeignKey(s => s.AccountsPayableId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.COGSAccount)
                       .WithMany()
                       .HasForeignKey(s => s.COGSAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.ExpensesAccount)
                       .WithMany()
                       .HasForeignKey(s => s.ExpensesAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.InputVATAccount)
                       .WithMany()
                       .HasForeignKey(s => s.InputVATAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.OutputVATAccount)
                       .WithMany()
                       .HasForeignKey(s => s.OutputVATAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.SalesRevenueAccount)
                       .WithMany()
                       .HasForeignKey(s => s.SalesRevenueAccountId)
                       .OnDelete(DeleteBehavior.Restrict);

            });
            

            modelBuilder.Entity<TbOrganizationCurrency>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.OrganizationCurrencies)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasOne(a => a.Currency)
                  .WithMany(a => a.OrganizationCurrencies)
                  .HasForeignKey(uc => uc.CurrencyId);

            });

            modelBuilder.Entity<TbJournalEntry>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.JournalEntries)
                      .HasForeignKey(uc => uc.OrganizationId);

                //  Index 
                entity.HasIndex(a => new { a.OrganizationId, a.IsPosted, a.IsDeleted, a.EntryDateUtc })
                      .HasDatabaseName("IX_JournalEntries_OrgId_Posted");

            });


            modelBuilder.Entity<TbSupplierBalance>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.SupplierBalances)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierBalances)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<TbCustomerBalance>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.CustomerBalances)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.CustomerBalances)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });



            modelBuilder.Entity<TbJournalEntryLine>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.JournalEntryLines)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.JournalEntry)
                  .WithMany(a => a.JournalEntryLines)
                  .HasForeignKey(uc => uc.JournalEntryId)
                  .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Account)
                      .WithMany(a => a.JournalEntryLines)
                      .HasForeignKey(uc => uc.AccountId);

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.CustomerJournalEntryLines)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierJournalEntryLines)
                      .HasForeignKey(uc => uc.SupplierId);

            });


            modelBuilder.Entity<TbSupplierPayment>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.SupplierPaymentVouchers)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierPaymentVouchers)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Account)
                      .WithMany(a => a.SupplierPaymentVouchers)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.PaymentDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();
            });

            modelBuilder.Entity<TbSupplierPaymentItem>(entity =>
            {

                entity.HasOne(a => a.SupplierPayment)
                      .WithMany(a => a.SupplierPaymentItems)
                      .HasForeignKey(uc => uc.PaymentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.PurchaseInvoice)
                      .WithMany(a => a.SupplierPaymentVoucherItems)
                      .HasForeignKey(uc => uc.PurchaseInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.IsDeleted, a.PaymentId });
            });

            modelBuilder.Entity<TbCustomerPaymentVoucher>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.CustomerPaymentVouchers)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.CustomerPaymentVouchers)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Account)
                      .WithMany(a => a.CustomerPaymentVouchers)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            

            modelBuilder.Entity<TbContactInfo>(entity =>
            {

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.CustomerContactInfos)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TbAddress>(entity =>
            {

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.CustomerAddresses)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict); ;
            });


            modelBuilder.Entity<TbCustomerPaymentVoucherItem>(entity =>
            {

                entity.HasOne(a => a.CustomerPaymentVoucher)
                      .WithMany(a => a.CustomerPaymentVoucherItems)
                      .HasForeignKey(uc => uc.VoucherId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.SalesInvoice)
                      .WithMany(a => a.CustomerPaymentVoucherItems)
                      .HasForeignKey(uc => uc.SalesInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TbPurchaseInvoice>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.PurchaseInvoices)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.PurchaseInvoices)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.PurchaseInvoices)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.IssueDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();

            });


            modelBuilder.Entity<TbSalesInvoice>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.SalesInvoices)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.SalesInvoices)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.SalesInvoices)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);


                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.IssueDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();

            });

            modelBuilder.Entity<TbSalesQuote>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.SalesQuotes)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.SalesQuotes)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.SalesQuotes)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.IssueDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();

            });
            
            modelBuilder.Entity<TbPurchaseOrder>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.PurchaseOrders)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.PurchaseOrders)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.PurchaseOrders)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.IssueDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();
            });           

            modelBuilder.Entity<TbPurchaseReturn>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.PurchaseReturns)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict); ;

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.PurchaseReturns)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); ;

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.PurchaseReturns)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.OriginalInvoice)
                      .WithMany(a => a.PurchaseReturns)
                      .HasForeignKey(uc => uc.OriginalInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.ReturnDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();
            });

            modelBuilder.Entity<TbSalesReturn>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.SalesReturns)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict); ;


                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.SalesReturns)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); ;

                entity.HasOne(a => a.Customer)
                      .WithMany(a => a.SalesReturns)
                      .HasForeignKey(uc => uc.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.OriginalInvoice)
                      .WithMany(a => a.SalesReturns)
                      .HasForeignKey(uc => uc.OriginalInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.OrganizationId, a.IsDeleted, a.ReturnDateUtc, a.ReferenceCode });

                entity.HasIndex(a => new { a.OrganizationId, a.ReferenceCode }).IsUnique();

            });
            

            modelBuilder.Entity<TbPurchaseReturnItem>(entity =>
            {

                entity.HasOne(a => a.PurchaseReturn)
                      .WithMany(a => a.PurchaseReturnItems)
                      .HasForeignKey(uc => uc.PurchaseReturnId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.PurchaseReturnItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.PurchaseReturnItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.OriginalInvoiceItem)
                      .WithMany(a => a.PurchaseReturnItems)
                      .HasForeignKey(uc => uc.OriginalInvoiceItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.IsDeleted, a.PurchaseReturnId });

            });


            modelBuilder.Entity<TbSalesReturnItem>(entity =>
            {

                entity.HasOne(a => a.SalesReturn)
                      .WithMany(a => a.SalesReturnItems)
                      .HasForeignKey(uc => uc.SalesReturnId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.SalesReturnItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.SalesReturnItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.OriginalInvoiceItem)
                      .WithMany(a => a.SalesReturnItems)
                      .HasForeignKey(uc => uc.OriginalInvoiceItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.SalesReturnId, a.IsDeleted });

            });
            


            modelBuilder.Entity<TbPurchaseReturnUsage>(entity =>
            {

                entity.HasOne(a => a.PurchaseReturn)
                      .WithMany(a => a.PurchaseReturnUsages)
                      .HasForeignKey(uc => uc.PurchaseReturnId)
                      .OnDelete(DeleteBehavior.Restrict);


            });

            modelBuilder.Entity<TbSalesReturnUsage>(entity =>
            {

                entity.HasOne(a => a.SalesReturn)
                      .WithMany(a => a.SalesReturnUsages)
                      .HasForeignKey(uc => uc.SalesReturnId)
                      .OnDelete(DeleteBehavior.Restrict);


            });

            

            modelBuilder.Entity<TbPurchaseInvoiceItem>(entity =>
            {

                entity.HasOne(a => a.PurchaseInvoice)
                      .WithMany(a => a.PurchaseInvoiceItems)
                      .HasForeignKey(uc => uc.PurchaseInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.PurchaseInvoiceItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.PurchaseInvoiceItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new {  a.IsDeleted, a.PurchaseInvoiceId});

            });

            modelBuilder.Entity<TbSalesInvoiceItem>(entity =>
            {

                entity.HasOne(a => a.SalesInvoice)
                      .WithMany(a => a.SalesInvoiceItems)
                      .HasForeignKey(uc => uc.SalesInvoiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.SalesInvoiceItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.SalesInvoiceItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(a => new { a.SalesInvoiceId, a.IsDeleted });

            });

            modelBuilder.Entity<TbSalesQuoteItem>(entity =>
            {

                entity.HasOne(a => a.SalesQuote)
                      .WithMany(a => a.SalesQuoteItems)
                      .HasForeignKey(uc => uc.SalesQuoteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.SalesQuoteItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.SalesQuoteItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

            });



            modelBuilder.Entity<TbPurchaseOrderItem>(entity =>
            {

                entity.HasOne(a => a.PurchaseOrder)
                      .WithMany(a => a.PurchaseOrderItems)
                      .HasForeignKey(uc => uc.PurchaseOrderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.PurchaseOrderItems)
                      .HasForeignKey(uc => uc.ProductId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Tax)
                      .WithMany(a => a.PurchaseOrderItems)
                      .HasForeignKey(uc => uc.TaxId)
                      .OnDelete(DeleteBehavior.Restrict);

            });


            modelBuilder.Entity<TbSupplier>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Suppliers)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasIndex(p => new { p.OrganizationId, p.Status, p.IsDeleted })
                     .HasDatabaseName("IX_TbSuppliers_Org_Status_IsDeleted");

                entity.HasIndex(p => new { p.OrganizationId, p.IsDeleted, p.CreatedDateUtc })
                      .HasDatabaseName("IX_TbSuppliers_Org_IsDeleted_CreatedDate");

            });

            modelBuilder.Entity<TbCustomer>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Customers)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasIndex(p => new { p.OrganizationId, p.Status, p.IsDeleted })
                  .HasDatabaseName("IX_TbCustomers_Org_Status_IsDeleted");

                entity.HasIndex(p => new { p.OrganizationId, p.IsDeleted, p.CreatedDateUtc })
                      .HasDatabaseName("IX_TbCustomers_Org_IsDeleted_CreatedDate");

            });
            

            modelBuilder.Entity<TbChartOfAccount>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.ChartOfAccounts)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Self-referencing relationship configuration
                entity.HasOne(e => e.Parent)
                      .WithMany(e => e.Children)
                      .HasForeignKey(e => e.ParentId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

            });


            modelBuilder.Entity<TbInventoryCount>(entity =>
            {

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.InventoryCounts)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(e => e.GainAccount)
                      .WithMany(e => e.InventoryGainCounts)
                      .HasForeignKey(e => e.GainAccountId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

                entity.HasOne(a => a.LossAccount)
                      .WithMany(a => a.InventoryLossCounts)
                      .HasForeignKey(uc => uc.LossAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<TbInventoryCountDetail>(entity =>
            {

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.InventoryCountDetails)
                      .HasForeignKey(uc => uc.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.InventoryCount)
                      .WithMany(a => a.InventoryCountDetails)
                      .HasForeignKey(uc => uc.InventoryCountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<TbInventory>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Inventories)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.Inventories)
                      .HasForeignKey(uc => uc.ProductId);

                entity.HasOne(a => a.Warehouse)
                  .WithMany(a => a.Inventories)
                  .HasForeignKey(uc => uc.WarehouseId);


                // Index للـ Aggregation في الفيو
                entity.HasIndex(i => new { i.OrganizationId, i.ProductId })
                      .IncludeProperties(i => new { i.AvailableQuantity })
                      .HasDatabaseName("IX_TbInventories_Org_Product");

            });

            modelBuilder.Entity<TbInventoryTransaction>(entity =>
            {

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.InventoryTransaction)
                      .HasForeignKey(uc => uc.ProductId);

                entity.HasOne(a => a.Warehouse)
                  .WithMany(a => a.InventoryTransaction)
                  .HasForeignKey(uc => uc.WarehouseId);

            });

            modelBuilder.Entity<TbTax>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Taxes)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(a => a.Account)
                      .WithMany(a => a.Taxes)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<TbWarehouse>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Warehouses)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.ChartOfAccount)
                      .WithMany(a => a.Warehouses)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });
            

            modelBuilder.Entity<TbWarehouseTransferItem>(entity =>
            {

                entity.HasOne(a => a.Product)
                      .WithMany(a => a.TransferItems)
                      .HasForeignKey(uc => uc.ProductId);

                entity.HasOne(a => a.WarehouseTransfer)
                      .WithMany(a => a.TransferItems)
                      .HasForeignKey(uc => uc.TransferId);

            });         


            modelBuilder.Entity<TbPlanField>(entity =>
            {
                entity.HasOne(a => a.Package)
                      .WithMany(a => a.PlanFields)
                      .HasForeignKey(uc => uc.PackageId);
            });

            modelBuilder.Entity<TbProduct>(entity =>
            {
                entity.HasOne(a => a.Unit)
                      .WithMany(a => a.Products)
                      .HasForeignKey(uc => uc.UnitId);

                entity.HasOne(a => a.Category)
                      .WithMany(a => a.Products)
                      .HasForeignKey(uc => uc.CategoryId);

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Products)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Index للـ Pagination + OrderBy CreatedDate
                entity.HasIndex(p => new { p.OrganizationId, p.IsDeleted, p.CreatedDateUtc })
                      .HasDatabaseName("IX_TbProducts_Org_CreatedDate");

            });


            modelBuilder.Entity<TbWarehouseTransfer>(entity =>
            {
                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.WarehouseTransfers)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Source)
                      .WithMany(a => a.SourceTransferes)
                      .HasForeignKey(uc => uc.SourceId)
                       .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Destination)
                  .WithMany(a => a.DestinationTransferes)
                  .HasForeignKey(uc => uc.DestinationId)
                  .OnDelete(DeleteBehavior.Restrict); 

            });
            

            modelBuilder.Entity<TbBranch>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Branches)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Country)
                      .WithMany(a => a.Branches)
                      .HasForeignKey(uc => uc.CountryId)
                      .OnDelete(DeleteBehavior.Restrict); ;

            });

            modelBuilder.Entity<TbSubscription>(entity =>
            {

                entity.HasOne(a => a.Organization)
                      .WithMany(a => a.Subscriptions)
                      .HasForeignKey(uc => uc.OrganizationId);

                entity.HasOne(a => a.Plan)
                  .WithMany(a => a.Subscriptions)
                  .HasForeignKey(uc => uc.PlanId);
            });

            modelBuilder.Entity<TbOrganization>(entity =>
            {

                entity.HasOne(a => a.Client)
                      .WithMany(a => a.Organizations)
                      .HasForeignKey(uc => uc.ClientId);

                entity.HasOne(a => a.Country)
                      .WithMany(a => a.Organizations)
                      .HasForeignKey(uc => uc.CountryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.OrganizationSector)
                  .WithMany(a => a.Organizations)
                  .HasForeignKey(uc => uc.OrganizationSectorId);

                entity.HasOne(a => a.OrganizationSize)
                  .WithMany(a => a.Organizations)
                  .HasForeignKey(uc => uc.OrganizationSizeId);
            });

            modelBuilder.Entity<TbUnit>(entity =>
            {

                entity.HasOne(a => a.Orgainzation)
                      .WithMany(a => a.Units)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ✅ Index للفلترة والترتيب
                entity.HasIndex(e => new { e.OrganizationId, e.IsDeleted, e.CreatedDateUtc })
                    .HasDatabaseName("IX_TbUnits_Org_Deleted_Created");
            });

            modelBuilder.Entity<TbCategory>(entity =>
            {

                entity.HasOne(a => a.Orgainzation)
                      .WithMany(a => a.Categories)
                      .HasForeignKey(uc => uc.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                // ✅ Index للفلترة والترتيب
                entity.HasIndex(e => new { e.OrganizationId, e.IsDeleted, e.CreatedDateUtc })
                    .HasDatabaseName("IX_TbCategories_Org_Deleted_Created");
            });

            //Views
            modelBuilder.Entity<VwProduct>().HasNoKey().ToView("VwProducts");
            modelBuilder.Entity<VwInventoryTransaction>().HasNoKey().ToView("VwInventoryTransactions");
            modelBuilder.Entity<VwWarehouseInventory>().HasNoKey().ToView("VwWarehouseInventories");
            modelBuilder.Entity<VwChartOfAccount>().HasNoKey().ToView("VwChartOfAccounts");
            modelBuilder.Entity<VwWarehouseTransfer>().HasNoKey().ToView("VwWarehouseTransfers");
            modelBuilder.Entity<VwInventoryProduct>().HasNoKey().ToView("VwInventoryProducts");
            modelBuilder.Entity<VwInventoryCount>().HasNoKey().ToView("VwInventoryCounts");
            modelBuilder.Entity<VwInventoryCountDetail>().HasNoKey().ToView("VwInventoryCountDetails");
            modelBuilder.Entity<VwSupplierPaymentDetail>().HasNoKey().ToView("VwSupplierPaymentDetails");
            modelBuilder.Entity<VwSupplierPayment>().HasNoKey().ToView("VwSupplierPayments");
            modelBuilder.Entity<VwPurchaseInvoiceDetail>().HasNoKey().ToView("VwPurchaseInvoiceDetails");
            modelBuilder.Entity<VwPurchaseOrderDetail>().HasNoKey().ToView("VwPurchaseOrderDetails");
            modelBuilder.Entity<VwPurchaseReturnDetail>().HasNoKey().ToView("VwPurchaseReturnDetails");
            modelBuilder.Entity<VwSalesQuoteDetail>().HasNoKey().ToView("VwSalesQuoteDetails");
            modelBuilder.Entity<VwSalesInvoiceDetail>().HasNoKey().ToView("VwSalesInvoiceDetails");
            modelBuilder.Entity<VwCustomerPaymentDetail>().HasNoKey().ToView("VwCustomerPaymentDetails");
            modelBuilder.Entity<VwCustomerPayment>().HasNoKey().ToView("VwCustomerPayments");
            modelBuilder.Entity<VwSalesReturnDetail>().HasNoKey().ToView("VwSalesReturnDetails");
            modelBuilder.Entity<VwJournalEntry>().HasNoKey().ToView("VwJournalEntries");
            modelBuilder.Entity<VwCustomersWithBalance>().HasNoKey().ToView("VwCustomersWithBalances");
            modelBuilder.Entity<VwSupplierWithBalance>().HasNoKey().ToView("VwSupplierWithBalances");
            modelBuilder.Entity<VwOrganizationRole>().HasNoKey().ToView("VwOrganizationRoles");
            modelBuilder.Entity<VwOrganizationUser>().HasNoKey().ToView("VwOrganizationUsers");
            modelBuilder.Entity<VwStockReportKPI>().HasNoKey().ToView("VwStockReportKPIs");


            //Stored Procedures
            modelBuilder.Entity<SpGetInventoryTransaction>().HasNoKey().ToView("SpGetInventoryTransactions");
            modelBuilder.Entity<SpGetCustomerFinancialSummary>().HasNoKey().ToView("SpGetCustomerFinancialSummary");
            modelBuilder.Entity<SpSupplierFinancialSummary>().HasNoKey().ToView("SpSupplierFinancialSummary");
            modelBuilder.Entity<SpGetProduct>().HasNoKey().ToView("SpGetProducts");
            modelBuilder.Entity<SpStockReport>().HasNoKey().ToView("SpStockReport");
            modelBuilder.Entity<SpSalesDashboardKpi>().HasNoKey().ToView("SpSalesDashboardKpis");
            modelBuilder.Entity<SpSalesTrendChart>().HasNoKey().ToView("SpSalesTrendCharts");
            modelBuilder.Entity<SpTopBuyingCustomer>().HasNoKey().ToView("SpTopBuyingCustomers");
            modelBuilder.Entity<SpTopSellingProduct>().HasNoKey().ToView("SpTopSellingProducts");
            modelBuilder.Entity<SpPurchaseDashboardKpi>().HasNoKey().ToView("SpPurchaseDashboardKpis");
            modelBuilder.Entity<SpPurchaseTrendChart>().HasNoKey().ToView("SpPurchaseTrendCharts");
            modelBuilder.Entity<SpTopReturnedProductsBySupplier>().HasNoKey().ToView("SpTopReturnedProductsBySuppliers");
            modelBuilder.Entity<SpCustomerBalanceReport>().HasNoKey().ToView("SpCustomerBalanceReports");
            modelBuilder.Entity<SpCustomerBalanceReportKpi>().HasNoKey().ToView("SpCustomerBalanceReportKpis");
            modelBuilder.Entity<SpSupplierBalanceReport>().HasNoKey().ToView("SpSupplierBalanceReports");
            modelBuilder.Entity<SpSupplierBalanceReportKpi>().HasNoKey().ToView("SpSupplierBalanceReportKpis");
            modelBuilder.Entity<SpProfitAndLossStatement>().HasNoKey().ToView("SpProfitAndLossStatements");
            modelBuilder.Entity<SpBalanceSheet>().HasNoKey().ToView("SpBalanceSheets");
            modelBuilder.Entity<SpTrialBalance>().HasNoKey().ToView("SpTrialBalances");
            
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<string>().HaveMaxLength(150);
        }

    }
}
