using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Accounting
{
    public enum TransactionSourceType
    {
        SalesInvoice = 1,
        SalesReturn = 2,
        PurchaseInvoice = 1,
        PurchaseReturn = 2,
        Payment = 3,
        Refund = 4,
        DebitNote = 5,
        CreditNote = 6,
        OpeningBalance = 7,
        Adjustment = 8
    }
}
