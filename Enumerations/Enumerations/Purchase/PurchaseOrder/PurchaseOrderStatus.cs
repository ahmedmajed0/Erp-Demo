using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Purchase.PurchaseOrder
{
    public enum PurchaseOrderStatus
    {
        Draft = 1,  // Order is created but not yet approved
        Approved = 2,  // Order is approved and ready for invoicing
        Invoiced = 3,  // Order has been converted to a purchase invoice
        Cancelled = 4   // Order has been cancelled
    }
}
