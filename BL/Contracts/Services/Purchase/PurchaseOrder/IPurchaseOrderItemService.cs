using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderItemService : IBaseService<TbPurchaseOrderItem, PurchaseOrderItemDto>
    {
        Task<List<PurchaseOrderItemDto>> GetItemsByPurchaseOrderIdAsync(Guid invoiceId);
    }

}
