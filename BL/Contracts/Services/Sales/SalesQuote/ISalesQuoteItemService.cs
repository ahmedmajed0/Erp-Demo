using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseOrder;
using Domains.Entities.Sales.SalesQuote;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteItemService : IBaseService<TbSalesQuoteItem, SalesQuoteItemDto>
    {
        Task<List<SalesQuoteItemDto>> GetItemsBySalesQuoteIdAsync(Guid salesQuoteId);
    }
}
