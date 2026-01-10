using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface IVwSalesQuoteDetailService
    {
        Task<VwSalesQuoteDetailDto> FindBySalesQuoteIdAsync(Guid salesQuoteId);
    }
}
