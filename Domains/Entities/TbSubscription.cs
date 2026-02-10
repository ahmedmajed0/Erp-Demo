using Common.Enumerations.Subscription;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Package;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class TbSubscription : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public SubscriptionStatus SubscriptionStatus { get; set; }


        //Relationships
        public Guid OrganizationId { get; set; }
        public Guid PlanId { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual TbPlan? Plan { get; set; }
    }
}
