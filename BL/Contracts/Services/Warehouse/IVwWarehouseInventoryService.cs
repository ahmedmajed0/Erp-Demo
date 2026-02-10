using Shared.DTOs.Warehouse;

namespace BL.Contracts.Services.Warehouse
{
    public interface IVwWarehouseInventoryService
    {
        Task<IEnumerable<VwWarehouseInventoryDto>> GetAllAsync(Guid productId);
    }
}
