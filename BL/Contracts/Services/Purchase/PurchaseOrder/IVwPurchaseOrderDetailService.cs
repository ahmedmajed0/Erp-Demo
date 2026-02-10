using Shared.DTOs.Purchase.PurchaseOrder;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IVwPurchaseOrderDetailService
    {
        Task<VwPurchaseOrderDetailDto> FindByOrderIdAsync(Guid orderId);

    }
}
