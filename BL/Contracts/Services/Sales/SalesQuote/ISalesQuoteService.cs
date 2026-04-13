using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesQuote;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteService : IBaseService<TbSalesQuote, SalesQuoteDto>
    {
        #region Command methods 

        Task<OperationResult> SaveAsync(SalesQuoteDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ConvertToInvoiceAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);

        #endregion



        #region Query methods 

        Task<PaginatedDataModel<SalesQuoteDto>> GetPageAsync(SalesQuoteSearchDto criteriaModel);
        Task<SalesQuotePreviewDto> GetPreviewAsync(Guid salesQuoteId);
        Task<SalesQuoteDto> FindWithDetailsByIdAsync(Guid id);

        #endregion
    }
}
