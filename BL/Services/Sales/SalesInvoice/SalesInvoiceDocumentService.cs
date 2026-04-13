using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Documents.Sales.SalesInvoice;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;

namespace BL.Services.Sales.SalesInvoice
{
    public class SalesInvoiceDocumentService : ISalesInvoiceDocumentService
    {
        private readonly ISalesInvoiceService _salesInvoiceService;

        public SalesInvoiceDocumentService(ISalesInvoiceService salesInvoiceService)
        {
            _salesInvoiceService = salesInvoiceService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid invoiceId)
        {
            var preview = await _salesInvoiceService.GetPreviewAsync(invoiceId);
            var document = new SalesInvoicePdfDocument(preview);
            var pdfBytes = document.GeneratePdf();
            return PdfResult.Success(pdfBytes, preview.Invoice.ReferenceCode, ErpResources.PurchaseInvoice);
        }
    }
}
