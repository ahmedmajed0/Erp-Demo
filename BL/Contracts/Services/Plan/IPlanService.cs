using BL.Contracts.Services.Base;
using Domains.Entities.Package;
using Shared.DTOs.Package;

namespace BL.Contracts.Services.Package
{
    public interface IPlanService : IBaseService<TbPlan, PlanDto>
    {
        new Task<IEnumerable<PlansWithFieldsDto>> GetAllAsync();
        Task<PlanDto> GettFreePlanAsync();
        Task<bool> SaveAsync(PlansWithFieldsDto dto, Guid userId);
    }
}
