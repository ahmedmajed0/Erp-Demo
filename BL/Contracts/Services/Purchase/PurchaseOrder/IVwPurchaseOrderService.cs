using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IVwPurchaseOrderService
    {
        Task<PaginatedDataModel<VwPurchaseOrderDto>> GetPageAsync(PurchaseSearchDto criteriaModel);
    }
}
