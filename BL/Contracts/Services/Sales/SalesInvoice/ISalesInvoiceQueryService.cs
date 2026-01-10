using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceQueryService
    {
        Task<SalesInvoicePreviewDto> GetSalesInvoicePreviewAsync(Guid salesInvoiceId);
    }
}
