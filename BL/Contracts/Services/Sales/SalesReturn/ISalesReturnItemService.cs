using BL.Contracts.Services.Base;
using Domains.Entities.Sales.SalesReturn;
using Shared.DTOs.Sales.SalesReturn;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface ISalesReturnItemService : IBaseService<TbSalesReturnItem, SalesReturnItemDto>
    {
        Task<List<SalesReturnItemDto>> GetItemsByReturnIdAsync(Guid salesReturnId);
    }
}
