using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.Customer
{
    public class SpGetCustomerFinancialSummaryDto
    {
        public decimal TotalInvoicesAmount { get; set; }
        public int InvoicesCount { get; set; }
        public decimal TotalOutstandingAmount { get; set; }
        public decimal TotalOverdueAmount { get; set; }
    }
}
