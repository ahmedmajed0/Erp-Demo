using DAL.Models;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseInvoice
{
    public interface IVwPurchaseInvoiceService
    {
        Task<PaginatedDataModel<VwPurchaseInvoiceDto>> GetPageAsync(PurchaseSearchDto criteriaModel);
        Task<PurchaseInvoiceDetailsDto> GetInvoiceDetailsAsync(Guid invoiceId);
    }
}
