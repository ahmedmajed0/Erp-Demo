using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Inventory.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IVwInventoryCountService
    {
        Task<PaginatedDataModel<VwInventoryCountDto>> GetPageAsync(InventoryCountSearchDto criteriaModel);
        Task<VwInventoryCountDto> FindByIdAsync(Guid id);
    }
}
