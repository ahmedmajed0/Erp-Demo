using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using DAL.Models;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Tax;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Category;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Tax;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderService : IBaseService<TbPurchaseOrder, PurchaseOrderDto>
    {
        Task<OperationResult> CreatePurchaseInvoiceFromOrderAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> PurchaseOrderHandlerAsync(PurchaseOrderDto dto, List<IFormFile> attachments, SaveActionType submitAction);

        //Custom
        Task<PurchaseOrderDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();
    }
}
