using Shared.DTOs.Sales.SalesQuote;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface IVwSalesQuoteDetailService
    {
        Task<VwSalesQuoteDetailDto> FindBySalesQuoteIdAsync(Guid salesQuoteId);
    }
}
