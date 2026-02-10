using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseOrder;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderItemService : IBaseService<TbPurchaseOrderItem, PurchaseOrderItemDto>
    {
        Task<List<PurchaseOrderItemDto>> GetItemsByPurchaseOrderIdAsync(Guid invoiceId);
    }

}
