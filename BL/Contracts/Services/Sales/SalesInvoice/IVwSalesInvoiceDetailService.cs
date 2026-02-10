using Shared.DTOs.Sales.SalesInvoice;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface IVwSalesInvoiceDetailService
    {
        Task<VwSalesInvoiceDetailDto> FindBySalesInvoiceIdAsync(Guid salesInvoiceId);
    }
}
