using Shared.DTOs.Inventory.InventoryCount;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IVwInventoryCountDetailService
    {
        Task<IEnumerable<VwInventoryCountDetailDto>> GetAllAsync(Guid inventoryCountId);
    }
}
