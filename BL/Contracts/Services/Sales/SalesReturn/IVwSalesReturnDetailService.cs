using Shared.DTOs.Sales.SalesReturn;

namespace BL.Contracts.Services.Sales.SalesReturn
{
    public interface IVwSalesReturnDetailService
    {
        Task<VwSalesReturnDetailDto> FindByReturnIdAsync(Guid returnId);
    }
}
