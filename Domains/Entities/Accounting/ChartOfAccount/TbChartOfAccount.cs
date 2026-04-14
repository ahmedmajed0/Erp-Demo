using Common.Enumerations.Accounting;
using Domains.Entities.Accounting.JournalEntry;
using Domains.Entities.Base;
using Domains.Entities.Purchase.SupplierPayment;
using Domains.Entities.Tax;
using Domains.Entities.Warehouse;

namespace Domains.Entities.Accounting.ChartOfAccount
{
    public class TbChartOfAccount : BaseEntity 
    {
        public Guid? ParentId { get; set; }
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Description { get; set; }

        public AccountType? AccountType { get; set; }      
        public AccountCategory AccountCategory { get; set; } 
        public AccountNature AccountNature { get; set; }     
        public AccountStatus AccountStatus { get; set; }   
        public bool IsPostingAccount { get; set; }

        public virtual TbChartOfAccount? Parent { get; set; }
        public virtual ICollection<TbTax> Taxes { get; set; } = new HashSet<TbTax>();
        public virtual ICollection<TbWarehouse> Warehouses { get; set; } = new HashSet<TbWarehouse>();
        public virtual ICollection<TbChartOfAccount> Children { get; set; } = new HashSet<TbChartOfAccount>();
        public virtual ICollection<TbSupplierPayment> SupplierPaymentVouchers { get; set; } = new HashSet<TbSupplierPayment>();
        public virtual ICollection<TbJournalEntryLine> JournalEntryLines { get; set; } = new HashSet<TbJournalEntryLine>();

    }
}
