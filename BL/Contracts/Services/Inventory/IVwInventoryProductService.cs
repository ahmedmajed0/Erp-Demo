using Shared.DTOs.Inventory;

namespace BL.Contracts.Services.Inventory
{
    public interface IVwInventoryProductService
    {
        Task<VwInventoryProductDto> FindAsync(Guid warehouseId, Guid productId);
        Task<IEnumerable<VwInventoryProductDto>> GetAllByWarehouseIdAsync(Guid warehouseId);
    }
}
