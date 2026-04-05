using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Documents.Purchase.PurchaseReturn;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseReturn
{
    public class PurchaseReturnDocumentService : IPurchaseReturnDocumentService
    {
        private readonly IPurchaseReturnService _purchaseReturnService;

        public PurchaseReturnDocumentService(IPurchaseReturnService purchaseReturnService)
        {
            _purchaseReturnService = purchaseReturnService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid returnId)
        {
            var preview = await _purchaseReturnService.GetPreviewAsync(returnId);
            var document = new PurchaseReturnPdfDocument(preview);
            var pdfBytes = document.GeneratePdf();

            return PdfResult.Success(
                pdfBytes,
                preview.PurchaseReturn.ReferenceCode,
                prefix: ErpResources.PurchaseReturn
            );
        }
    }
}
