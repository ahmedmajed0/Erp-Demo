using Common.Enumerations.Subscription;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Subscription
{
    public class SubscriptionDto : BaseDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public SubscriptionStatus SubscriptionStatus { get; set; }
        public Guid ClientId { get; set; }
        public Guid PlanId { get; set; }
    }
}
