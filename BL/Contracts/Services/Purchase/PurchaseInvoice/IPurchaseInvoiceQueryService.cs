using Shared.DTOs.Purchase.PurchaseInvoice;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceQueryService
    {
        Task<PurchaseInvoicePreviewDto> GetInvoicePreviewAsync(Guid invoiceId);
    }
}
