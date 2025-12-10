using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Purchase.PurchaseInvoice
{
    public enum PurchaseStatus
    {
        Draft = 1,
        Approved = 2,
        Completed = 3,
        PartiallyPaid = 4,
        Paid = 5,
        Cancelled = 6
    }
}
