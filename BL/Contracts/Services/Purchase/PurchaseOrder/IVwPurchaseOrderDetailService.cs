using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.PurchaseOrder
{
    public interface IVwPurchaseOrderDetailService
    {
        Task<VwPurchaseOrderDetailDto> FindByOrderIdAsync(Guid orderId);

    }
}
