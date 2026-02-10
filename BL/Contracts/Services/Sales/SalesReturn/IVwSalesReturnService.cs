using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface IVwSalesReturnService
    {
        Task<PaginatedDataModel<VwSalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel);
    }
}
