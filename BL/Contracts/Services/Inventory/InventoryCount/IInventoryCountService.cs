using BL.Contracts.Services.Base;
using Domains.Entities.Inventory.InventoryCount;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IInventoryCountService : IBaseService<TbInventoryCount, InventoryCountDto>
    {
        Task<OperationResult> ApproveAsync(Guid id, Guid userId);
        Task<OperationResult> InventoryCountHandlerAsync(InventoryCountFormDto dto , Guid userId, string submitAction);

        //Custom
        Task<InventoryCountFormDto> FindWithDetailsByIdAsyn(Guid? id);
    }
}
