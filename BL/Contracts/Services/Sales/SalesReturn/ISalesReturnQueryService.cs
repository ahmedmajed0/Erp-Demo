using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnQueryService
    {
        Task<SalesReturnPreviewDto> GetSalesReturnePreviewAsync(Guid returnId);
        Task<SalesInvoiceFullDto> GetInvoiceDetailsAsync(Guid invoiceId);
    }
}
