using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesReturn;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Sales.SalesReturn;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnService : IBaseService<TbSalesReturn, SalesReturnDto>
    {
        Task<PaginatedDataModel<SalesReturnDto>> GetPageAsync(SalesSearchDto criteriaModel);

        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> SalesReturnHandlerAsync(SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction);

        //Custom
        Task<SalesReturnDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();

        Task<SalesReturnFormDto> PrepareInvoiceForReturnAsync(Guid invoiceId);
    }
}
