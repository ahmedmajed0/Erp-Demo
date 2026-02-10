using Shared.DTOs.Purchase.PurchaseOrder;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderQueryService
    {
        Task<PurchaseOrderPreviewDto> GetPurchaseOrderePreviewAsync(Guid orderId);
    }
}
