using BL.Contracts.Services.Base;
using Domains.Entities.Sales.SalesReturn;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels.ResultModels;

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
