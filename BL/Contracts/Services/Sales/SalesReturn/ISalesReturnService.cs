using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesReturn;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnService : IBaseService<TbSalesReturn, SalesReturnDto>
    {
        #region Command methods 
        Task<OperationResult> SaveAsync(SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ApproveAsync(Guid id);
        new Task<OperationResult> DeleteAsync(Guid id);
        #endregion

        #region Query methods 
        Task<PaginatedDataModel<SalesReturnDto>> GetPageAsync(SalesReturnSearchDto criteriaModel);
        Task<SalesReturnPreviewDto> GetPreviewAsync(Guid returnId);
        Task<SalesReturnDto> FindWithDetailsByIdAsync(Guid id);
        #endregion
    }
}
