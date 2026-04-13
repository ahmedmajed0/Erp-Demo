using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceDocumentService
    {
        Task<PdfResult> GeneratePdfAsync(Guid invoiceId);
    }
}
