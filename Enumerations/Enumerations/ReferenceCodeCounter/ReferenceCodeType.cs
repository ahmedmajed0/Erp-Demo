using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.ReferenceCodeCounter
{
    public enum ReferenceCodeType
    {
        Supplier = 1,
        JournalEntry = 2,
        PurchaseOrder = 3,
        PurchaseInvoice = 4,
        InventoryTransaction = 5,
        SupplierPayment = 6,
    }
}
