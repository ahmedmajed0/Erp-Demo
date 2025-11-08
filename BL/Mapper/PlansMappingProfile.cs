using Domains.Entities.Package;
using Shared.DTOs.Package;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigurePlanMappings()
        {

            CreateMap<TbPlan, PlanDto>().ReverseMap();
            CreateMap<TbPlanField, PlanFieldDto>().ReverseMap();
        }
    }
}
