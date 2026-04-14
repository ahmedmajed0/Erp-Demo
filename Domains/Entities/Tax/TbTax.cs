using Common.Enumerations.Tax;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;

namespace Domains.Entities.Tax
{
    public class TbTax : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public decimal Rate { get; set; }
        public TaxType Type { get; set; }
        public Guid OrganizationId { get; set; }
        public bool AllowAccountOverride { get; set; }
        public Guid AccountId { get; set; }

        // Relationships
        public virtual TbChartOfAccount? Account { get; set; }
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
        public virtual ICollection<TbPurchaseOrderItem> PurchaseOrderItems { get; set; } = new HashSet<TbPurchaseOrderItem>();
    }
}
