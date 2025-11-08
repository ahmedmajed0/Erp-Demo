using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Inventory;
using Domains.Entities.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory
{
    public interface IInventoryService : IBaseService<TbInventory, InventoryDto>
    {
        Task<bool> SaveAsync(InventoryDto dto, Guid organizationId, Guid userId);
        Task<bool> CreateAsync(InventoryDto dto, Guid organizationId, Guid userId);
        Task<bool> UpdateAsync(InventoryDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> IncreaseQuantityAsync(EditInventoryQuantityDto dto, Guid organizationId, Guid userId);
        Task<OperationResult> DecreaseQuantityAsync(EditInventoryQuantityDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<InventoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);
        Task<IEnumerable<InventoryDto>> GetAllAsync(Guid productId,Guid organizationId);
        Task<InventoryDto> FindByWarehouseIdAsync(Guid warehouseId, Guid productId, Guid organizationId);
    }
}
