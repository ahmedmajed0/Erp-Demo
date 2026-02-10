using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IVwPurchaseInvoiceService
    {
        Task<PaginatedDataModel<VwPurchaseInvoiceDto>> GetPageAsync(PurchaseSearchDto criteriaModel);
        Task<PurchaseInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId);
    }
}
