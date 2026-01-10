using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class SalesReturnFormDto
    {
        public SalesInvoiceFullDto OriginalInvoiceDetails { get; set; } = new();
        public SalesReturnDto SalesReturn { get; set; } = new();
    }
}
