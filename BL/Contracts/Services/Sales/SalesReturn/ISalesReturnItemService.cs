using BL.Contracts.Services.Base;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Sales.SalesReturn;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnItemService : IBaseService<TbSalesReturnItem, SalesReturnItemDto>
    {
        Task<List<SalesReturnItemDto>> GetItemsByReturnIdAsync(Guid salesReturnId);
    }
}
