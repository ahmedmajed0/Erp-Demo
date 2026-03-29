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
        Task<PaginatedDataModel<PurchaseInvoiceDto>> GetPageAsync(PurchaseInvoiceSearchDto criteriaModel);
        Task<OperationResult> SaveAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        new Task<PurchaseInvoiceDto> FindByIdAsync(Guid id);
        Task<OperationResult> ApproveAsync(Guid id);

        Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId);

        //Custom
        Task<PurchaseInvoicePreviewDto> GetPreviewAsync(Guid purchaseInvoiceId, bool includePaymentsAndReturns = true);
        Task<PurchaseInvoicePreviewDto> GetReturnableItemsPreviewAsync(Guid invoiceId, Guid? currentReturnId = null);
    }
}
