using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnService : IBaseService<TbPurchaseReturn, PurchaseReturnDto>
    {
        Task<PaginatedDataModel<PurchaseReturnDto>> GetPageAsync(PurchaseReturnSearchDto criteriaModel);
        Task<OperationResult> SaveAsync(PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        new Task<PurchaseReturnDto> FindByIdAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);
        new Task<OperationResult> DeleteAsync(Guid id);

        //Custom
        Task<PurchaseReturnPreviewDto> GetPreviewAsync(Guid returnId);

    }
}
