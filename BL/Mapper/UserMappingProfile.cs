using Domains.Identity;
using Shared.DTOs.Organization;
using Shared.DTOs.User.Client;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureUserMappings()
        {
            // User account mappings
            CreateMap<ClientRegistrationDto, ApplicationUser>().
                ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)).ReverseMap();

            CreateMap<OrganizationUserDto, ApplicationUser>().
                ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email)).ReverseMap();
            CreateMap<TbClient, ClientDto>().ReverseMap();

        }
    }
}
