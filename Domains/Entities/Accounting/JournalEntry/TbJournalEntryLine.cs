using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Purchase.Supplier;

namespace Domains.Entities.Accounting.JournalEntry
{
    public class TbJournalEntryLine : BaseEntity
    {
        public Guid JournalEntryId { get; set; }
        public Guid AccountId { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid? SupplierId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Notes { get; set; }

        public virtual TbJournalEntry? JournalEntry { get; set; } 
        public virtual TbChartOfAccount? Account { get; set; } 
        public virtual TbSupplier? Supplier { get; set; } 
    }
}
