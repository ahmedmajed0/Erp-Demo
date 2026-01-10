using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnQueryService
    {
        Task<SalesReturnPreviewDto> GetSalesReturnePreviewAsync(Guid returnId);
        Task<SalesInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId);
    }
}
