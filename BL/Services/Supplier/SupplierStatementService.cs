using BL.Contracts.Services.Supplier;
using Shared.DTOs.Supplier;

namespace BL.Services.Supplier
{
    public class SupplierStatementService : ISupplierStatementService
    {

        private readonly IVwSupplierWithBalanceService _vwSupplierWithBalanceService;
        private readonly ISpSupplierFinancialSummaryService _spSupplierFinancialSummaryService;
        public SupplierStatementService(
            IVwSupplierWithBalanceService vwSupplierWithBalanceService,
            ISpSupplierFinancialSummaryService spSupplierFinancialSummaryService)
        {
            _vwSupplierWithBalanceService = vwSupplierWithBalanceService;
            _spSupplierFinancialSummaryService = spSupplierFinancialSummaryService;
        }
        public async Task<SupplierStatementDto> GetSupplierStatementAsync(Guid supplierId)
        {
            try
            {

                var supplierStatementDto = new SupplierStatementDto
                {
                    Supplier = await _vwSupplierWithBalanceService.FindBySupplierIdAsync(supplierId),
                    FinancialSummary = await _spSupplierFinancialSummaryService.FindBySupplierIdAsync(supplierId)
                };
                return supplierStatementDto;
            }
            catch (Exception ex)
            {
                // Log the exception (logging mechanism not shown here)
                throw new ApplicationException("An error occurred while retrieving the supplier statement.", ex);
            }
        }
    }
}
