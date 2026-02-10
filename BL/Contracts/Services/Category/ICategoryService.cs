using BL.Contracts.Services.Base;
using Domains.Entities.Category;
using Shared.DTOs.Category;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Category
{
    public interface ICategoryService : IBaseService<TbCategory, CategoryDto>
    {
        Task<PaginatedDataModel<CategoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel);
    }
}
