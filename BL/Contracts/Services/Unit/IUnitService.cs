using BL.Contracts.Services.Base;
using DAL.Models;
using Domains.Entities.Package;
using Domains.Entities.Unit;
using Shared.DTOs.Package;
using Shared.DTOs.Unit;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Unit
{
    public interface IUnitService : IBaseService<TbUnit, UnitDto>
    {
        Task<bool> SaveAsync(UnitDto dto, Guid organizationId, Guid userId);
        Task<PaginatedDataModel<UnitDto>> GetPageAsync(BaseSearchCriteriaModel criteriaModel, Guid organizationId);

        Task<IEnumerable<UnitDto>> GetAllAsync( Guid OrganizationId);
    }
}
