using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels.PaginationModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Customer
{
    public class CustomerStatementDto
    {
        public VwCustomersWithBalanceDto Customer { get; set; } = new VwCustomersWithBalanceDto();
        public SpGetCustomerFinancialSummaryDto FinancialSummary { get; set; } = new SpGetCustomerFinancialSummaryDto();
    }
}
