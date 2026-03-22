using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IVwPurchaseReturnService
    {
        Task<PaginatedDataModel<VwPurchaseReturnDto>> GetPageAsync(PurchaseReturnSearchDto criteriaModel);
    }
}
