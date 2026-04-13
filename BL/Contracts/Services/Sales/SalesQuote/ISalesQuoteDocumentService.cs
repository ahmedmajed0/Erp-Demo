using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesQuote
{
    public interface ISalesQuoteDocumentService
    {
        Task<PdfResult> GeneratePdfAsync(Guid salesQuoteId);
    }
}
