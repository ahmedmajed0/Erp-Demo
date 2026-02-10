using Shared.DTOs.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier
{
    public class SupplierStatementDto
    {
        public VwSupplierWithBalanceDto Supplier { get; set; } = new VwSupplierWithBalanceDto();
        public SpSupplierFinancialSummaryDto FinancialSummary { get; set; } = new SpSupplierFinancialSummaryDto();
    }
}
