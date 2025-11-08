using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Category;
using Domains.Entities.Package;
using Shared.DTOs.Category;
using Shared.DTOs.Package;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Category
{
    public interface ICategoryService : IBaseService<TbCategory, CategoryDto>
    {
        Task<bool> SaveAsync(CategoryDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<CategoryDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);
        Task<IEnumerable<CategoryDto>> GetAllAsync( Guid OrganizationId);
    }
}
