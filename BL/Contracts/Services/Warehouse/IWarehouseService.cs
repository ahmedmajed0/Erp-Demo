using BL.Contracts.Services.Base;
using Domains.Entities.Warehouse;
using Shared.DTOs.Warehouse;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Warehouse
{
    public interface IWarehouseService : IBaseService<TbWarehouse, WarehouseDto>
    {
        Task<PaginatedDataModel<WarehouseDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
