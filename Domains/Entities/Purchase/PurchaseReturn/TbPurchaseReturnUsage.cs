using Common.Enumerations.Purchase.PurchaseReturn;
using Domains.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturnUsage : BaseEntity
    {
        public Guid PurchaseReturnId { get; set; }

        public PurchaseReturnUsageType UsageType { get; set; }
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   PaymentVoucherId  | PurchaseInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDate { get; set; }

        public virtual TbPurchaseReturn? PurchaseReturn { get; set; }
    }
}
