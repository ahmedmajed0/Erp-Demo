using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Attachment;
using Domains.Entities.Base;
using Domains.Entities.Category;
using Domains.Entities.Inventory;
using Domains.Entities.PaymentTerm;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Purchase.SupplierPayment;
using Domains.Entities.ReferenceCodeSequence;
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Entities.Warehouse;
using Domains.Identity;
using Domains.Procedures.Supplier;
using Domains.Views.Product;
using Domains.Views.Purchase.PurchaseInvoice;
using Domains.Views.Purchase.PurchaseOrder;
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
        public virtual DbSet<TbSupplier> TbSuppliers { get; set; }
        public virtual DbSet<TbProduct> TbProducts { get; set; }
        public virtual DbSet<TbCategory> TbCategories { get; set; }
        public virtual DbSet<TbWarehouse> TbWarehouses { get; set; }
        public virtual DbSet<TbPaymentTerm> TbPaymentTerms { get; set; }
        public virtual DbSet<TbInventory> TbInventories { get; set; }
        public virtual DbSet<TbChartOfAccount> TbChartOfAccounts { get; set; }
        public virtual DbSet<TbJournalEntry> TbJournalEntries { get; set; }
        public virtual DbSet<TbJournalEntryLine> TbJournalEntryLines { get; set; }
        public virtual DbSet<TbInventoryTransaction> TbInventoryTransactions { get; set; }
        public virtual DbSet<TbPurchaseInvoice> TbPurchaseInvoices { get; set; }
        public virtual DbSet<TbPurchaseInvoiceItem> TbPurchaseInvoiceItems { get; set; }
        public virtual DbSet<TbPurchaseOrder> TbPurchaseOrders { get; set; }
        public virtual DbSet<TbPurchaseOrderItem> TbPurchaseOrderItems { get; set; }
        public virtual DbSet<TbAttachment> TbAttachments { get; set; }
        public virtual DbSet<TbSupplierPayment> TbSupplierPayments { get; set; }
        public virtual DbSet<TbSupplierPaymentItem> TbSupplierPaymentItems { get; set; }
        public virtual DbSet<TbSupplierBalance> TbSupplierBalances { get; set; }
        public virtual DbSet<TbReferenceCodeSequence> TbReferenceCodeSequences { get; set; }

        



        //Views
        public virtual DbSet<VwProduct> VwProducts { get; set; }
        public virtual DbSet<VwPurchaseInvoiceDetail> VwPurchaseInvoiceDetails { get; set; }
        public virtual DbSet<VwPurchaseOrderDetail> VwPurchaseOrderDetails { get; set; }



        //Stored Procedure

        public virtual DbSet<SpSupplierFinancialSummary> SpSupplierFinancialSummary { get; set; }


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


            modelBuilder.Entity<TbSupplierBalance>(entity =>
            {


                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierBalances)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });



            modelBuilder.Entity<TbJournalEntryLine>(entity =>
            {


                entity.HasOne(a => a.JournalEntry)
                  .WithMany(a => a.JournalEntryLines)
                  .HasForeignKey(uc => uc.JournalEntryId)
                  .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Account)
                      .WithMany(a => a.JournalEntryLines)
                      .HasForeignKey(uc => uc.AccountId);

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierJournalEntryLines)
                      .HasForeignKey(uc => uc.SupplierId);

            });


            modelBuilder.Entity<TbSupplierPayment>(entity =>
            {

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.SupplierPaymentVouchers)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Account)
                      .WithMany(a => a.SupplierPaymentVouchers)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);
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


            modelBuilder.Entity<TbPurchaseInvoice>(entity =>
            {

                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.PurchaseInvoices)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.PurchaseInvoices)
                      .HasForeignKey(uc => uc.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);

            });


         
            
            modelBuilder.Entity<TbPurchaseOrder>(entity =>
            {
                entity.HasOne(a => a.Warehouse)
                      .WithMany(a => a.PurchaseOrders)
                      .HasForeignKey(uc => uc.WarehouseId)
                      .OnDelete(DeleteBehavior.Restrict); 

                entity.HasOne(a => a.Supplier)
                      .WithMany(a => a.PurchaseOrders)
                      .HasForeignKey(uc => uc.SupplierId)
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
            

            modelBuilder.Entity<TbChartOfAccount>(entity =>
            {

                // Self-referencing relationship configuration
                entity.HasOne(e => e.Parent)
                      .WithMany(e => e.Children)
                      .HasForeignKey(e => e.ParentId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

            });


            modelBuilder.Entity<TbInventory>(entity =>
            {
                entity.HasOne(a => a.Product)
                      .WithMany(a => a.Inventories)
                      .HasForeignKey(uc => uc.ProductId);

                entity.HasOne(a => a.Warehouse)
                  .WithMany(a => a.Inventories)
                  .HasForeignKey(uc => uc.WarehouseId);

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
                entity.HasOne(a => a.Account)
                      .WithMany(a => a.Taxes)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<TbWarehouse>(entity =>
            {

                entity.HasOne(a => a.ChartOfAccount)
                      .WithMany(a => a.Warehouses)
                      .HasForeignKey(uc => uc.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

            });
             
            modelBuilder.Entity<TbProduct>(entity =>
            {
                entity.HasOne(a => a.Unit)
                      .WithMany(a => a.Products)
                      .HasForeignKey(uc => uc.UnitId);

                entity.HasOne(a => a.Category)
                      .WithMany(a => a.Products)
                      .HasForeignKey(uc => uc.CategoryId);

            });

            //Views
            modelBuilder.Entity<VwProduct>().HasNoKey().ToView("VwProducts");
            modelBuilder.Entity<VwPurchaseInvoiceDetail>().HasNoKey().ToView("VwPurchaseInvoiceDetails");
            modelBuilder.Entity<VwPurchaseOrderDetail>().HasNoKey().ToView("VwPurchaseOrderDetails");


            //Stored Procedures
            modelBuilder.Entity<SpSupplierFinancialSummary>().HasNoKey().ToView("SpSupplierFinancialSummary");
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<string>().HaveMaxLength(150);
        }

    }
}
