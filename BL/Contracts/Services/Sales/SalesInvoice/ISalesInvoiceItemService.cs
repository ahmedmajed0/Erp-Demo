using BL.Contracts.Services.Base;
using Domains.Entities.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesInvoice;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceItemService : IBaseService<TbSalesInvoiceItem, SalesInvoiceItemDto>
    {
        Task<List<SalesInvoiceItemDto>> GetItemsBySalesInvoiceIdAsync(Guid salesInvoiceId);
    }
}
