using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesInvoice;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceService : IBaseService<TbSalesInvoice, SalesInvoiceDto>
    {
        #region Command methods 

        Task<OperationResult> SaveAsync(SalesInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ApproveAsync(Guid id);
        #endregion


        #region Query methods 
        Task<PaginatedDataModel<SalesInvoiceDto>> GetPageAsync(SalesInvoiceSearchDto criteriaModel);
        Task<IEnumerable<SalesInvoiceDto>> GetUnPaidInvoicesByCustomerIdAsync(Guid customerId);
        Task<SalesInvoiceDto> FindWithDetailsByIdAsync(Guid id);

        Task<SalesInvoicePreviewDto> GetPreviewAsync(Guid salesInvoiceId, bool includePaymentsAndReturns = true);
        Task<SalesInvoicePreviewDto> GetReturnableItemsPreviewAsync(Guid salesInvoiceId, Guid? currentReturnId = null);
        #endregion

    }
}
