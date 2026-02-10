using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.PurchaseReturn;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnItemService : IBaseService<TbPurchaseReturnItem, PurchaseReturnItemDto>
    {
        Task<List<PurchaseReturnItemDto>> GetItemsByReturnIdAsync(Guid purchaseReturnId);
    }
}
