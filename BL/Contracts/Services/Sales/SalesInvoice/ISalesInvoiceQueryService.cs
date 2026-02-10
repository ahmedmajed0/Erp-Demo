using Shared.DTOs.Sales.SalesInvoice;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceQueryService
    {
        Task<SalesInvoicePreviewDto> GetSalesInvoicePreviewAsync(Guid salesInvoiceId);
    }
}
