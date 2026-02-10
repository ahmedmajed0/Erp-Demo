using BL.Contracts.Services.Base;
using Domains.Entities.Inventory;
using Shared.DTOs.Inventory;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesReturn;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.ResultModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Inventory
{
    public interface IInventoryService : IBaseService<TbInventory, InventoryDto>
    {
        Task<OperationResult> IncreaseQuantityAsync(EditInventoryQuantityDto dto);
        Task<OperationResult> DecreaseQuantityAsync(EditInventoryQuantityDto dto);
        Task<PaginatedDataModel<InventoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
        Task<IEnumerable<InventoryDto>> GetAllAsync(Guid productId);
        Task<InventoryDto> FindByWarehouseIdAsync(Guid warehouseId, Guid productId);

        // Purchase Module
        Task<OperationResult> AddPurchasedItemsToInventoryAsync(Guid warehouseId, List<PurchaseInvoiceItemDto> items);
        Task<OperationResult> DeductReturnedItemsToInventoryAsync(Guid warehouseId, List<PurchaseReturnItemDto> items);


        // Sales Module
        Task<OperationResult> DeductSalesItemsFromInventoryAsync(Guid warehouseId, List<SalesInvoiceItemDto> items);

        Task<OperationResult> AddReturnedSalesItemsToInventoryAsync(Guid warehouseId, List<SalesReturnItemDto> items);
    }
}
