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
        Customer = 2,
        JournalEntry = 3,
        PurchaseOrder = 4,
        PurchaseInvoice = 5,
        PurchaseReturn = 6,
        SalesInvoice = 7,
        SupplierPayment = 8,
        SalesQuote = 9,
        SalesReturn = 10,
    }
}
