using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Documents.Purchase.PurchaseInvoice;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceDocumentService : IPurchaseInvoiceDocumentService
    {
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;

        public PurchaseInvoiceDocumentService(IPurchaseInvoiceService purchaseInvoiceService)
        {
            _purchaseInvoiceService = purchaseInvoiceService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid invoiceId)
        {
            var preview = await _purchaseInvoiceService.GetPreviewAsync(invoiceId);
            var document = new PurchaseInvoicePdfDocument(preview);
            var pdfBytes = document.GeneratePdf();
            return PdfResult.Success(pdfBytes, preview.Invoice.ReferenceCode, ErpResources.PurchaseInvoice);
        }
    }
}
