using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IPurchaseOrderService : IBaseService<TbPurchaseOrder, PurchaseOrderDto>
    {
        #region Command methods 
        Task<OperationResult> SaveAsync(PurchaseOrderDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ConvertToInvoiceAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);
        #endregion

        #region Query methods 
        Task<PaginatedDataModel<PurchaseOrderDto>> GetPageAsync(PurchaseOrderSearchDto criteriaModel);
        Task<PurchaseOrderPreviewDto> GetPreviewAsync(Guid purchaseOrderId);
        Task<PurchaseOrderDto> GetByIdAsync(Guid id);
        #endregion
    }
}
