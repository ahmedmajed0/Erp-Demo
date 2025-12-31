using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceItemService : IBaseService<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>
    {
        Task<List<PurchaseInvoiceItemDto>> GetItemsByInvoiceIdAsync(Guid invoiceId);
    }
}
