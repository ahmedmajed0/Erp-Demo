using Domains.Entities;
using Domains.Identity;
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
        private void ConfigureUserMappings()
        {
            // User account mappings
            CreateMap<ClientRegistrationDto, ApplicationUser>().
                ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)).ReverseMap();
            CreateMap<TbClient, ClientDto>().ReverseMap();

        }
    }
}
