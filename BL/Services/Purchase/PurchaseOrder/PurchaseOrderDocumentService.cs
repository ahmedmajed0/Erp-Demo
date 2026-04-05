using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.PurchaseOrder
{
    public class PurchaseOrderDocumentService : IPurchaseOrderDocumentService
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public PurchaseOrderDocumentService(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid orderId)
        {
            var preview = await _purchaseOrderService.GetPreviewAsync(orderId);
            var document = new PurchaseOrderPdfDocument(preview);
            var pdfBytes = document.GeneratePdf();
            return PdfResult.Success(pdfBytes, preview.PurchaseOrder.ReferenceCode, ErpResources.PurchaseOrder);
        }
    }
}
