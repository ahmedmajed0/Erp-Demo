using Common.Enumerations.Purchase.PurchaseReturn;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class PurchaseReturnUsageDto : BaseDto
    {
        public Guid PurchaseReturnId { get; set; }

        public PurchaseReturnUsageType UsageType;
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   PaymentVoucherId  |  OriginalInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDate { get; set; }
    }
}
