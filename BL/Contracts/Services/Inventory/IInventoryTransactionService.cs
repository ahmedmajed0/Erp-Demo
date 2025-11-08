using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Inventory;
using Shared.DTOs.Inventory;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory
{

    public interface IInventoryTransactionService : IBaseService<TbInventoryTransaction, InventoryTransactionDto>
    {
        Task<bool> SaveAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId);
        Task<bool> CreateAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId);
        Task<bool> UpdateAsync(InventoryTransactionDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<InventoryTransactionDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);
        Task<IEnumerable<InventoryTransactionDto>> GetAllAsync(Guid productId);
        Task<LastInventoryTransactionDto> GetLastTransactionDataAsync(Guid productId, Guid warehouseId);
    }
}
