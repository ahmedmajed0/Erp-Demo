using Shared.DTOs.Sales.SalesQuote;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteQueryService
    {
        Task<SalesQuotePreviewDto> GetSalesQuotePreviewAsync(Guid salesQuoteId);
    }
}
