using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Accounting
{
    public enum AccountCategory
    {
        Assets = 1,        // الأصول
        Liabilities = 2,   // الخصوم
        Equity = 3,        // حقوق الملكية
        Revenue = 4,       // الإيرادات
        Expenses = 5       // المصروفات
    }
}
