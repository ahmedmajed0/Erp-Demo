using Domains.Entities;
using Domains.Identity;
using Shared.DTOs.Subscription;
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
        private void ConfigureSubscriptionMappings()
        {
            // User account mappings
            CreateMap<TbSubscription, SubscriptionDto>().ReverseMap();

        }
    }
}
