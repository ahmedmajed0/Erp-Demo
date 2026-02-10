using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Customer
{
    public class SpGetCustomerFinancialSummary
    {
        public decimal TotalInvoicesAmount { get; set; }
        public int InvoicesCount { get; set; }
        public decimal TotalOutstandingAmount { get; set; }
        public decimal TotalOverdueAmount { get; set; }
    }
}
