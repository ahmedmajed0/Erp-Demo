using Shared.DTOs.Purchase.PurchaseInvoice;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IVwPurchaseInvoiceDetailService
    {
        Task<VwPurchaseInvoiceDetailDto> FindByInvoiceIdAsync(Guid invoiceId);
    }
}
