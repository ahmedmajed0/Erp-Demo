using BL.Contracts.Services.Base;
using Domains.Entities.Unit;
using Shared.DTOs.Unit;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Unit
{
    public interface IUnitService : IBaseService<TbUnit, UnitDto>
    {
        Task<PaginatedDataModel<UnitDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
