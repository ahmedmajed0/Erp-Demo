using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Inventory
{
    public interface ISpGetInventoryTransactionService
    {
        Task<PaginatedDataModel<SpGetInventoryTransactionDto>> GetPageAsync(InventorySearchDto searchModel, Guid organizationId);
    }
}
