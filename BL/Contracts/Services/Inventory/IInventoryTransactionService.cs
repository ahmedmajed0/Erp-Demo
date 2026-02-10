using BL.Contracts.Services.Base;
using Domains.Entities.Inventory;
using Shared.DTOs.Inventory;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Inventory
{

    public interface IInventoryTransactionService : IBaseService<TbInventoryTransaction, InventoryTransactionDto>
    {
        Task<PaginatedDataModel<InventoryTransactionDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
        Task<IEnumerable<InventoryTransactionDto>> GetAllAsync(Guid productId);
        Task<LastInventoryTransactionDto> GetLastTransactionDataAsync(Guid productId, Guid warehouseId);

        Task<OperationResult> AddOpeningBalanceTransactionAsync(Guid productId, Guid warehouseId, decimal amount, decimal unitCost);



        Task<string> GenerateNextReferenceCodeAsync(Guid productId, Guid warehouseId);
    }
}
