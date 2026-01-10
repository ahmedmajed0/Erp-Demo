using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface IVwSalesReturnDetailService
    {
        Task<VwSalesReturnDetailDto> FindByReturnIdAsync(Guid returnId);
    }
}
