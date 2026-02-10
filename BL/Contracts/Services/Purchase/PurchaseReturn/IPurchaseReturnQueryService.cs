using Shared.DTOs.Purchase.PurchaseReturn;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnQueryService
    {
        Task<PurchaseReturnPreviewDto> GetPurchaseReturnePreviewAsync(Guid returnId);
    }
}
