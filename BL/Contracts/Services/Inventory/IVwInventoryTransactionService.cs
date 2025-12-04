using DAL.Models;
using Domains.Views.Inventory;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory
{
    public interface IVwInventoryTransactionService
    {
        Task<PaginatedDataModel<VwInventoryTransactionDto>> GetPageAsync(InventorySearchDto searchModel);
        Task<IEnumerable<VwInventoryTransactionDto>> GetLast10Async(Guid productId);
        Task<IEnumerable<VwInventoryTransactionDto>> GetAllAsync(Guid productId);
        Task<VwInventoryTransactionDto> FindByIdAsync(Guid productId);
    }
}
