using BL.Contracts.Services.Sales.SalesQuote;
using BL.Documents.Sales.SalesQuote;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;

namespace BL.Services.Sales.SalesQuote
{
    public class SalesQuoteDocumentService : ISalesQuoteDocumentService
    {
        private readonly ISalesQuoteService _salesQuoteService;

        public SalesQuoteDocumentService(ISalesQuoteService salesQuoteService)
        {
            _salesQuoteService = salesQuoteService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid salesQuoteId)
        {
            var preview = await _salesQuoteService.GetPreviewAsync(salesQuoteId);
            var document = new SalesQuotePdfDocument(preview);
            var pdfBytes = document.GeneratePdf();
            return PdfResult.Success(pdfBytes, preview.SalesQuote.ReferenceCode, ErpResources.SalesQuote);
        }
    }
}
