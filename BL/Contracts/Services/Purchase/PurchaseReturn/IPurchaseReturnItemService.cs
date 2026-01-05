using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnItemService : IBaseService<TbPurchaseReturnItem, PurchaseReturnItemDto>
    {
        Task<List<PurchaseReturnItemDto>> GetItemsByReturnIdAsync(Guid purchaseReturnId);
    }
}
