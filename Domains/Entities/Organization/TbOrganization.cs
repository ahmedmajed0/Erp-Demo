using Common.Enumerations.Organization;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Base;
using Domains.Entities.Category;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Inventory;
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
using Domains.Entities.Tax;
using Domains.Entities.Unit;
using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Domains.Identity;

namespace Domains.Entities.Organization
{
    public class TbOrganization : BaseEntity
    {
        public string Name { get; set; } = null!;
        //Relationships
        public Guid ClientId { get; set; }
        public Guid CountryId { get; set; }
        public Guid OrganizationSectorId { get; set; }
        public Guid OrganizationSizeId { get; set; }
        public OrganizationStatus OrganizationStatus { get; set; }
        public string? District { get; set; }
        public string? CommercialRegistrationNo { get; set; }
        public bool? IsVATRegistered { get; set; }
        public string? VATNumber { get; set; }
        public string? ImagePath { get; set; }
        public DateTime? FiscalYearStartDate { get; set; }
        public DateTime? LockDate { get; set; }

        public virtual TbClient? Client { get; set; }
        public virtual TbCountry? Country { get; set; }
        public virtual TbOrganizationSize? OrganizationSize { get; set; }
        public virtual TbOrganizationSector? OrganizationSector { get; set; }
        public virtual TbOrganizationAccountingSetting? OrganizationAccountingSetting { get; set; }
        public virtual ICollection<TbTax> Taxes { get; set; } = new HashSet<TbTax>();
        public virtual ICollection<TbUnit> Units { get; set; } = new HashSet<TbUnit>();
        public virtual ICollection<TbBranch> Branches { get; set; } = new HashSet<TbBranch>();
        public virtual ICollection<TbProduct> Products { get; set; } = new HashSet<TbProduct>();
        public virtual ICollection<TbWarehouseTransfer> WarehouseTransfers { get; set; } = new HashSet<TbWarehouseTransfer>();
        public virtual ICollection<TbCategory> Categories { get; set; } = new HashSet<TbCategory>();
        public virtual ICollection<TbWarehouse> Warehouses { get; set; } = new HashSet<TbWarehouse>();
        public virtual ICollection<TbCustomer> Customers { get; set; } = new HashSet<TbCustomer>();
        public virtual ICollection<TbSupplier> Suppliers { get; set; } = new HashSet<TbSupplier>();
        public virtual ICollection<TbInventory> Inventories { get; set; } = new HashSet<TbInventory>();
        public virtual ICollection<TbSubscription> Subscriptions { get; set; } = new HashSet<TbSubscription>();
        public virtual ICollection<TbChartOfAccount> ChartOfAccounts { get; set; } = new HashSet<TbChartOfAccount>();
        public virtual ICollection<TbPurchaseReturn> PurchaseReturns { get; set; } = new HashSet<TbPurchaseReturn>();
        public virtual ICollection<TbPurchaseInvoice> PurchaseInvoices { get; set; } = new HashSet<TbPurchaseInvoice>();
        public virtual ICollection<TbSalesInvoice> SalesInvoices { get; set; } = new List<TbSalesInvoice>();
        public virtual ICollection<TbSalesQuote> SalesQuotes { get; set; } = new List<TbSalesQuote>();
        public virtual ICollection<TbPurchaseOrder> PurchaseOrders { get; set; } = new HashSet<TbPurchaseOrder>();
        public virtual ICollection<TbOrganizationCurrency> OrganizationCurrencies { get; set; } = new HashSet<TbOrganizationCurrency>();
        public virtual ICollection<TbSupplierPayment> SupplierPaymentVouchers { get; set; } = new HashSet<TbSupplierPayment>();
        public virtual ICollection<TbCustomerPaymentVoucher> CustomerPaymentVouchers { get; set; } = new List<TbCustomerPaymentVoucher>();
        public virtual ICollection<TbSalesReturn> SalesReturns { get; set; } = new HashSet<TbSalesReturn>();
        public virtual ICollection<TbJournalEntry> JournalEntries { get; set; } = new HashSet<TbJournalEntry>();
        public virtual ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();
        public virtual ICollection<TbCustomerBalance> CustomerBalances { get; set; } = new HashSet<TbCustomerBalance>();
        public virtual ICollection<TbSupplierBalance> SupplierBalances { get; set; } = new HashSet<TbSupplierBalance>();
        public virtual ICollection<TbOrganizationRole> OrganizationRoles { get; set; } = new HashSet<TbOrganizationRole>();
        public virtual ICollection<TbOrganizationUser> OrganizationUsers { get; set; } = new HashSet<TbOrganizationUser>();
        public virtual ICollection<TbOrganizationUserRole> OrganizationUserRoles { get; set; } = new HashSet<TbOrganizationUserRole>();
        public virtual ICollection<TbReferenceCodeSequence> ReferenceCodeSequences { get; set; } = new HashSet<TbReferenceCodeSequence>();
    }
}
