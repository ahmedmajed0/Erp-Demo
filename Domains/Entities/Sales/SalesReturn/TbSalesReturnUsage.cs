using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Sales.SalesReturn
{
    public class TbSalesReturnUsage : BaseEntity
    {
        public Guid SalesReturnId { get; set; }

        public InvoiceReturnUsageType UsageType { get; set; }
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   PaymentVoucherId  | PurchaseInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDate { get; set; }

        public virtual TbSalesReturn? SalesReturn { get; set; }
    }
}
