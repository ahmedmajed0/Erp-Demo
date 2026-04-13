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
        #region Command methods 
        Task<OperationResult> SaveAsync(PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ApproveAsync(Guid id);
        new Task<OperationResult> DeleteAsync(Guid id);
        #endregion


        #region Query methods 
        Task<PaginatedDataModel<PurchaseReturnDto>> GetPageAsync(PurchaseReturnSearchDto criteriaModel);
        Task<PurchaseReturnPreviewDto> GetPreviewAsync(Guid returnId);
        Task<PurchaseReturnDto> FindWithDetailsByIdAsync(Guid id);
        #endregion


    }
}
