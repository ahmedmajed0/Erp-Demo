using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Operational.Customer
{
    public class SpCustomerBalanceReportKpiDto
    {
        public int TotalCustomers { get; set; }
        public decimal TotalInvoices { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalReturns { get; set; }
        public decimal TotalOutstanding { get; set; }
    }
}
