using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Sales.SalesInvoice;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesInvoice
{
    public interface ISalesInvoiceItemService : IBaseService<TbSalesInvoiceItem, SalesInvoiceItemDto>
    {
        Task<List<SalesInvoiceItemDto>> GetItemsBySalesInvoiceIdAsync(Guid salesInvoiceId);
    }
}
