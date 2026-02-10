using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.GeneralModels.ResultModels;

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
