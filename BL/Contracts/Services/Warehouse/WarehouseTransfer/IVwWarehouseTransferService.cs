using DAL.Models;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse.WarehouseTransfer.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Warehouse.WarehouseTransfer
{
    public interface IVwWarehouseTransferService
    {
        Task<PaginatedDataModel<VwWarehouseTransferDto>> GetPageAsync(TransferSearchDto searchModel, Guid organizationId);
        Task<IEnumerable<VwWarehouseTransferDto>> GetAllAsync(Guid organizationId);
    }
}
