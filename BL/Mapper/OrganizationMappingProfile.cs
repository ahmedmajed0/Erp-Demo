using Domains.Entities.Organization;
using Domains.Identity;
using Shared.DTOs.Organization;
using Shared.DTOs.User.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
