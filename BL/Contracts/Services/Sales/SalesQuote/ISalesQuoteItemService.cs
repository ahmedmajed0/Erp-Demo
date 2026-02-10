using BL.Contracts.Services.Base;
using Domains.Entities.Sales.SalesQuote;
using Shared.DTOs.Sales.SalesQuote;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteItemService : IBaseService<TbSalesQuoteItem, SalesQuoteItemDto>
    {
        Task<List<SalesQuoteItemDto>> GetItemsBySalesQuoteIdAsync(Guid salesQuoteId);
    }
}
