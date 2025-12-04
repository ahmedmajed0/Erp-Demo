using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
