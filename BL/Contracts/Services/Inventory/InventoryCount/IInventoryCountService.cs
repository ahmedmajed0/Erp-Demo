using BL.Contracts.Services.Base;
using Domains.Entities.Inventory.InventoryCount;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IInventoryCountService : IBaseService<TbInventoryCount, InventoryCountDto>
    {
        Task<OperationResult> CreateDraftAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> CreateAndApproveAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> ApproveAsync(Guid id, Guid userId);
        Task<OperationResult> UpdateDraftAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> InventoryCountHandlerAsync(InventoryCountFormDto dto, Guid organizationId, Guid userId, string submitAction);


        //Custom
        Task<InventoryCountFormDto> FindWithDetailsByIdAsyn(Guid? id, Guid organizationId);
    }
}
