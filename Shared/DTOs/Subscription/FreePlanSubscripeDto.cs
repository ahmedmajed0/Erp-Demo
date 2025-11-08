using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Shared.DTOs.Organization;
using Shared.DTOs.Package;
using Shared.DTOs.User.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Subscription
{
    public class FreePlanSubscripeDto
    {
        public FreePlanSubscripeDto()
        {
            Plan = new PlanDto();
            Client = new ClientRegistrationDto();
            Organization = new OrganizationDto();
        }
        [ValidateNever]
        public PlanDto Plan { get; set; }
        public ClientRegistrationDto Client { get; set; }
        public OrganizationDto Organization { get; set; }
    }
}
