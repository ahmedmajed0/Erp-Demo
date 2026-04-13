namespace Shared.DTOs.Purchase.Supplier
{
    public class SupplierOverviewDto
    {
        public VwSupplierWithBalanceDto SupplierWithBalance { get; set; } = new VwSupplierWithBalanceDto();
        public SpSupplierFinancialSummaryDto FinancialSummary { get; set; } = new SpSupplierFinancialSummaryDto();
    }
}
