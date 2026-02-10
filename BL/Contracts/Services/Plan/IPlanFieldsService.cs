using BL.Contracts.Services.Base;
using Domains.Entities.Package;
using Shared.DTOs.Package;

namespace BL.Contracts.Services.Package
{
    public interface IPlanFieldsService : IBaseService<TbPlanField, PlanFieldDto>
    {
        Task<IEnumerable<PlanFieldDto>> GetFieldsByPackageIdAsync(Guid packageId);
    }
}
