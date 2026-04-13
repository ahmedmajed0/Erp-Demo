using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Entities.Base;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturnUsage : BaseEntity
    {
        public Guid PurchaseReturnId { get; set; }

        public InvoiceReturnUsageType UsageType { get; set; }
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   PaymentVoucherId  | PurchaseInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDateUtc { get; set; }

        public virtual TbPurchaseReturn? PurchaseReturn { get; set; }
    }
}
