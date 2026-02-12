using Domains.Entities.Organization;
using Domains.Views.Organization;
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

            // Organization Role mappings
            CreateMap<VwOrganizationRole, VwOrganizationRoleDto>().ReverseMap();
            CreateMap<VwOrganizationUser, VwOrganizationUserDto>().ReverseMap();

        }
    }
}
