using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseInvoice;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceItemService : IBaseService<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>
    {
        Task<List<PurchaseInvoiceItemDto>> GetItemsByInvoiceIdAsync(Guid invoiceId);
    }
}
