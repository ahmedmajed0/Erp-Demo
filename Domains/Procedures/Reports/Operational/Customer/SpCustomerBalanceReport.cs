using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Operational.Customer
{
    public class SpCustomerBalanceReport
    {
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string CustomerCode { get; set; } = null!;
        public decimal OpeningBalance { get; set; }
        public decimal TotalInvoices { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal CurrentBalance { get; set; }
        public int TotalCount { get; set; }
    }
}
