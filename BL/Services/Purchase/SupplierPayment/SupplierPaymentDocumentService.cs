using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Documents.Purchase.SupplierPayment;
using QuestPDF.Fluent;
using Resources;
using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Purchase.SupplierPayment
{
    public class SupplierPaymentDocumentService : ISupplierPaymentDocumentService
    {
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;

        public SupplierPaymentDocumentService(IVwSupplierPaymentDetailService vwSupplierPaymentDetailService)
        {
            _vwSupplierPaymentDetailService = vwSupplierPaymentDetailService;
        }

        public async Task<PdfResult> GeneratePdfAsync(Guid paymentId)
        {
            var items = await _vwSupplierPaymentDetailService.GetByPaymentIdAsync(paymentId);
            var document = new SupplierPaymentPdfDocument(items);
            var pdfBytes = document.GeneratePdf();
            return PdfResult.Success(pdfBytes, items.First().ReferenceCode, ErpResources.SupplierPayments);
        }
    }
}
