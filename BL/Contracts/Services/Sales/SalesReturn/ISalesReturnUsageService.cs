using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesReturn;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnUsageService : IBaseService<TbSalesReturnUsage, SalesReturnUsageDto>
    {
        Task<OperationResult> ApplySalesReturnAsCreditAsync(ApplySalesReturnAsCreditDto dto);
        Task<OperationResult> RefundToCustomerAsync(RefundToCustomerDto dto);
        Task<IEnumerable<SalesReturnUsageDto>> GetUsagesByInvoiceAsync(Guid invoiceId);
        Task<IEnumerable<SalesReturnUsageDto>> GetUsagesBySalesReturnIdAsync(Guid salesReturnId);
        Task<decimal> GetTotalUsedAmountBySalesReturnIdAsync(Guid salesReturnId);
    }
}
