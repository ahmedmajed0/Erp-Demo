using BL.Contracts.Services.Base;
using Domains.Entities.Package;
using Shared.DTOs.Package;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Package
{
    public interface IPlanFieldsService : IBaseService<TbPlanField, PlanFieldDto>
    {
        Task<IEnumerable<PlanFieldDto>> GetFieldsByPackageIdAsync(Guid packageId);
    }
}
