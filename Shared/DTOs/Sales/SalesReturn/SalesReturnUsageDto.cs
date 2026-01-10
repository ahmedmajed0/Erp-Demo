using Common.Enumerations.Purchase.PurchaseReturn;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class SalesReturnUsageDto : BaseDto
    {
        public Guid SalesReturnId { get; set; }

        public InvoiceReturnUsageType UsageType { get; set; }
        // RefundCash | ApplyToInvoice
        public Guid ReferenceId { get; set; } //   PaymentVoucherId  | PurchaseInvoiceId 

        public decimal UsedAmount { get; set; }
        public DateTime UsedDate { get; set; }
    }
}
