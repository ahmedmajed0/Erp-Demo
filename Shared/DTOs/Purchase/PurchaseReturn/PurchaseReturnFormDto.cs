using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class PurchaseReturnFormDto
    {
        public PurchaseInvoicePreviewDto OriginalInvoiceDetails { get; set; } = new();
        public PurchaseReturnDto PurchaseReturn { get; set; } = new();
    }
}
