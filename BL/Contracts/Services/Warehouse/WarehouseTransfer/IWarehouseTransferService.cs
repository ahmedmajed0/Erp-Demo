using BL.Contracts.Services.Base;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Warehouse.WarehouseTransfer
{
    public interface IWarehouseTransferService : IBaseService<TbWarehouseTransfer, WarehouseTransferDto>
    {
        Task<OperationResult> CreateAsync(WarehouseTransferFormDto dto);
        Task<OperationResult> ReceiveAsync(Guid transferId);
        Task<OperationResult> CreateAndReceiveAsync(WarehouseTransferFormDto dto);

        // Custom
        Task<TransferWithItemsDto> GetTransferWithItemsAsync(Guid transferId);
    }
}
