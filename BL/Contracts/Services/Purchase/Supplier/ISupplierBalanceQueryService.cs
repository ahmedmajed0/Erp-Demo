using Shared.DTOs.Purchase.Search;
using Shared.DTOs.Purchase.Supplier;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Purchase.Supplier
{
    public interface ISupplierBalanceQueryService
    {
        Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel);
        Task<VwSupplierWithBalanceDto> GetSupplierWithBalanceByIdAsync(Guid supplierId);
        Task<SpSupplierFinancialSummaryDto> GetFinancialSummaryAsync(Guid supplierId);
    }
}
