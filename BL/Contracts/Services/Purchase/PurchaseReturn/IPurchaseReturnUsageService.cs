using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseReturn;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnUsageService : IBaseService<TbPurchaseReturnUsage, PurchaseReturnUsageDto>
    {
        Task<OperationResult> ApplyPurchaseReturnAsCreditAsync(ApplyPurchaseReturnAsCreditDto dto);
        Task<OperationResult> RefundFromSupplierAsync(RefundFromSupplierDto dto);
        Task<IEnumerable<PurchaseReturnUsageDto>> GetUsagesByInvoiceAsync(Guid invoiceId);
        Task<IEnumerable<PurchaseReturnUsageDto>> GetUsagesByPurchaseReturnIdAsync(Guid purchaseReturnId);
        Task<decimal> GetTotalUsedAmountByPurchaseReturnIdAsync(Guid purchaseReturnId);
    }
}
