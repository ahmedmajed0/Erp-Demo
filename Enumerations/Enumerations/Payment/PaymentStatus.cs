using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Payment
{
    public enum PaymentStatus
    {
        Unpaid = 0,         // لم يتم الدفع
        PartiallyPaid = 1,  // دفع جزئي
        FullyPaid = 2,      // مدفوع بالكامل
        Overdue = 3,         // متأخر عن موعد السداد
    }
}
