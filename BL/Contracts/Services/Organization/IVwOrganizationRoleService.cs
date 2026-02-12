using Shared.DTOs.Organization;
using Shared.DTOs.Product;
using Shared.DTOs.Product.SearchDto;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Organization
{
    public interface IVwOrganizationRoleService
    {
        Task<PaginatedDataModel<VwOrganizationRoleDto>> GetPageAsync(BaseSearchCriteriaModel searchModel);
        Task<IEnumerable<VwOrganizationRoleDto>> GetAllAsync();
    }
}
