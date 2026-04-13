using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.Search;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceService : IBaseService<TbPurchaseInvoice, PurchaseInvoiceDto>
    {
        #region Command methods 
        Task<OperationResult> SaveAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<OperationResult> ApproveAsync(Guid id);
        #endregion

        #region Query methods 
        Task<PaginatedDataModel<PurchaseInvoiceDto>> GetPageAsync(PurchaseInvoiceSearchDto criteriaModel);
        Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId);
        Task<PurchaseInvoiceDto> FindWithDetailsByIdAsync(Guid id);

        Task<PurchaseInvoicePreviewDto> GetPreviewAsync(Guid purchaseInvoiceId, bool includePaymentsAndReturns = true);
        Task<PurchaseInvoicePreviewDto> GetReturnableItemsPreviewAsync(Guid invoiceId, Guid? currentReturnId = null);
        #endregion


    }
}
