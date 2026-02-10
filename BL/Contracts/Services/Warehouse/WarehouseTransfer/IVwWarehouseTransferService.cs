using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse.WarehouseTransfer.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Warehouse.WarehouseTransfer
{
    public interface IVwWarehouseTransferService
    {
        Task<PaginatedDataModel<VwWarehouseTransferDto>> GetPageAsync(TransferSearchDto searchModel);
        Task<IEnumerable<VwWarehouseTransferDto>> GetAllAsync();
    }
}
