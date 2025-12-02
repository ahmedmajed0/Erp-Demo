using DAL.Models;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Inventory.SearchDto;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Inventory.InventoryCount
{
    public interface IVwInventoryCountService
    {
        Task<PaginatedDataModel<VwInventoryCountDto>> GetPageAsync(InventoryCountSearchDto criteriaModel, Guid organizationId);
        Task<VwInventoryCountDto> FindByIdAsync(Guid id);
    }
}
