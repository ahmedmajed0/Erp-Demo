using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Shared.DTOs.Supplier.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Supplier
{
    public interface IVwSupplierWithBalanceService
    {
        Task<PaginatedDataModel<VwSupplierWithBalanceDto>> GetPageAsync(SupplierSearchDto searchModel);

        Task<VwSupplierWithBalanceDto> FindBySupplierIdAsync(Guid supplierId);
    }
}
