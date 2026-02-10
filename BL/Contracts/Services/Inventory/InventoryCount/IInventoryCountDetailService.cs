using BL.Contracts.Services.Base;
using Domains.Entities.Inventory.InventoryCount;
using Shared.DTOs.Inventory.InventoryCount;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IInventoryCountDetailService : IBaseService<TbInventoryCountDetail, InventoryCountDetailDto>
    {
        Task<List<InventoryCountDetailDto>> GetByInventoryCountId(Guid id);
    }
}
