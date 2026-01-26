using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Accounting
{
    public enum JournalReferenceType
    {
        PurchaseInvoice = 1,
        PurchaseReturn = 2,
        SupplierPayment = 4,
        SupplierRefund = 5,
        SalesInvoice = 6,
        SalesReturn = 7,
        CustomerPayment = 8,
        CustomerRefund = 9,
        OpeningBalance = 10,

    }
}
