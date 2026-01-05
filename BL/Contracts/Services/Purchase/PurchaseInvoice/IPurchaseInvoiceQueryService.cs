using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceQueryService
    {
        Task<PurchaseInvoicePreviewDto> GetInvoicePreviewAsync(Guid invoiceId);
    }
}
