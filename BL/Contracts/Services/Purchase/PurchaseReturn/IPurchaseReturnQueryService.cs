using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseReturn
{
    public interface IPurchaseReturnQueryService
    {
        Task<PurchaseReturnPreviewDto> GetPurchaseReturnePreviewAsync(Guid returnId);
    }
}
