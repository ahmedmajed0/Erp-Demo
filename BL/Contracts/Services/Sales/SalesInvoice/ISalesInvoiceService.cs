using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesInvoice;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceService : IBaseService<TbSalesInvoice, SalesInvoiceDto>
    {
        Task<PaginatedDataModel<SalesInvoiceDto>> GetPageAsync(SalesSearchDto criteriaModel);

        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> SalesInvoiceHandlerAsync(SalesInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<IEnumerable<SalesInvoiceDto>> GetUnPaidInvoicesByCustomerIdAsync(Guid customerId);

        //Custom
        Task<SalesInvoiceDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();
    }
}
