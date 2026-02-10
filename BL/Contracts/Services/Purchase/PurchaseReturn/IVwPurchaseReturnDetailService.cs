using Shared.DTOs.Purchase.PurchaseReturn;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IVwPurchaseReturnDetailService
    {
        Task<VwPurchaseReturnDetailDto> FindByReturnIdAsync(Guid returnId);
    }
}
