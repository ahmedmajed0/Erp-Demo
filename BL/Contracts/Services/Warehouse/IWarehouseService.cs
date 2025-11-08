using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Package;
using Domains.Entities.Warehouse;
using Shared.DTOs.Package;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Warehouse
{
    public interface IWarehouseService : IBaseService<TbWarehouse, WarehouseDto>
    {
        Task<bool> SaveAsync(WarehouseDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<WarehouseDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);
        Task<IEnumerable<WarehouseDto>> GetAllAsync(Guid organizationId);
    }
}
