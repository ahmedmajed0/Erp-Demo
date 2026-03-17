using Shared.DTOs.Supplier.Procedures;
using Shared.DTOs.Supplier.Views;

namespace Shared.DTOs.Supplier
{
    public class SupplierStatementDto
    {
        public VwSupplierWithBalanceDto Supplier { get; set; } = new VwSupplierWithBalanceDto();
        public SpSupplierFinancialSummaryDto FinancialSummary { get; set; } = new SpSupplierFinancialSummaryDto();
    }
}
