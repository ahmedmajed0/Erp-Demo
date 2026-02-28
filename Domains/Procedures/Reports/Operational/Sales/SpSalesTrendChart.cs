using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Sales
{
    public class SpSalesTrendChart
    {
        // المفتاح الزمني → اليوم/الأسبوع/الشهر/... حسب GroupBy
        public DateTime DateKey { get; set; }

        // إجمالي المبيعات في اليوم/الفترة
        public decimal TotalSales { get; set; }

        // إجمالي المرتجعات في اليوم/الفترة
        public decimal TotalReturns { get; set; }

        // صافي المبيعات = TotalSales - TotalReturns
        public decimal NetSales { get; set; }
    }
}
