using Domains.Entities.Organization;
using Shared.DTOs.Organization;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureOrganizationMappings()
        {
            // Organization mappings
            CreateMap<TbOrganization, OrganizationDto>().ReverseMap();
            CreateMap<TbOrganizationSize, OrganizationSizeDto>().ReverseMap();
            CreateMap<TbOrganizationSector, OrganizationSectorDto>().ReverseMap();

        }
    }
}
