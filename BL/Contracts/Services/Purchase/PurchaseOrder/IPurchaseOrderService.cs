using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Tax;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderService : IBaseService<TbPurchaseInvoice, PurchaseOrderDto>
    {
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> PurchaseOrderHandlerAsync(PurchaseOrderDto dto, PurchaseOrderAction submitAction);

        //Custom
        Task<PurchaseOrderDto> FindWithDetailsAsync(Guid id);
    }
}
