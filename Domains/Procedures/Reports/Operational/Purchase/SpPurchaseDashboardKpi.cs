using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Purchase
{
    public class SpPurchaseDashboardKpi
    {
        public decimal TotalPurchases { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal NetPurchases { get; set; }
        public int TotalInvoices { get; set; }
    }
}
