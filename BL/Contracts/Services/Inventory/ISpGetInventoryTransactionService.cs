using DAL.Models;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.SearchDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory
{
    public interface ISpGetInventoryTransactionService
    {
        Task<PaginatedDataModel<SpGetInventoryTransactionDto>> GetPageAsync(InventorySearchDto searchModel, Guid organizationId);
    }
}
