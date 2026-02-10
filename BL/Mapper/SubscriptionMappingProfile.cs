using Domains.Entities;
using Shared.DTOs.Subscription;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureSubscriptionMappings()
        {
            // User account mappings
            CreateMap<TbSubscription, SubscriptionDto>().ReverseMap();

        }
    }
}
