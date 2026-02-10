using BL.Contracts.Services.Base;
using Common.Enumerations.Purchase.PurchaseOrder;
using Domains.Entities.Purchase.PurchaseInvoice;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceService : IBaseService<TbPurchaseInvoice, PurchaseInvoiceDto>
    {
        Task<OperationResult> ApproveAsync(Guid id);
        Task<OperationResult> PurchaseInvoiceHandlerAsync(PurchaseInvoiceDto dto, List<IFormFile> attachments, SaveActionType submitAction);
        Task<IEnumerable<PurchaseInvoiceDto>> GetUnPaidInvoicesBySupplierIdAsync(Guid supplierId);

        //Custom
        Task<PurchaseInvoiceDto> FindWithDetailsAsync(Guid id);

        Task<string> GenerateNextReferenceCodeAsync();
    }
}
