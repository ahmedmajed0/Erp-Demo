using Common.Enumerations.Accounting;
using Domains.Contracts;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Base;
using Domains.Entities.CustomerPaymentVoucher;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.SupplierPaymentVoucher;
using Domains.Entities.Tax;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Accounting.ChartOfAccount
{
    public class TbChartOfAccount : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Description { get; set; }

        public AccountType? AccountType { get; set; }        // ← جديد (null لو مش posting)
        public AccountCategory AccountCategory { get; set; } // بتتحسب تلقائي من AccountType
        public AccountNature AccountNature { get; set; }     // بتتحسب تلقائي من AccountType
        public AccountStatus AccountStatus { get; set; }     // Active / Archived
        public bool IsPostingAccount { get; set; }

        public virtual TbChartOfAccount? Parent { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual ICollection<TbTax> Taxes { get; set; } = new HashSet<TbTax>();
        public virtual ICollection<TbWarehouse> Warehouses { get; set; } = new HashSet<TbWarehouse>();
        public virtual ICollection<TbChartOfAccount> Children { get; set; } = new HashSet<TbChartOfAccount>();
        public virtual ICollection<TbInventoryCount> InventoryGainCounts { get; set; } = new HashSet<TbInventoryCount>();
        public virtual ICollection<TbInventoryCount> InventoryLossCounts { get; set; } = new HashSet<TbInventoryCount>();
        public virtual ICollection<TbSupplierPaymentVoucher> SupplierPaymentVouchers { get; set; } = new HashSet<TbSupplierPaymentVoucher>();
        public virtual ICollection<TbCustomerPaymentVoucher> CustomerPaymentVouchers { get; set; } = new List<TbCustomerPaymentVoucher>();
        public virtual ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();

    }
}
