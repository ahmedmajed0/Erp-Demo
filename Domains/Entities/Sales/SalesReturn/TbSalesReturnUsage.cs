using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Entities.Base;

namespace Domains.Entities.Sales.SalesReturn
{
    public class TbSalesReturnUsage : BaseEntity
    {
        public Guid SalesReturnId { get; set; }

        public InvoiceReturnUsageType UsageType { get; set; }
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   CustomerId  | SalesInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDateUtc { get; set; }

        public virtual TbSalesReturn? SalesReturn { get; set; }
    }
}
