using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Inventory
{
    public interface IVwInventoryTransactionService
    {
        Task<PaginatedDataModel<VwInventoryTransactionDto>> GetPageAsync(InventorySearchDto searchModel);
        Task<IEnumerable<VwInventoryTransactionDto>> GetLast10Async(Guid productId);
        Task<IEnumerable<VwInventoryTransactionDto>> GetAllAsync(Guid productId);
        Task<VwInventoryTransactionDto> FindByIdAsync(Guid productId);
    }
}
