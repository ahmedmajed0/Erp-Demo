using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IPurchaseInvoiceDocumentService
    {
        Task<PdfResult> GeneratePdfAsync(Guid invoiceId);
    }
}
