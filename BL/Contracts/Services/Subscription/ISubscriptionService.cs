using BL.Contracts.Services.Base;
using Domains.Entities;
using Shared.DTOs.Subscription;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Subscription
{
    public interface ISubscriptionService : IBaseService<TbSubscription, SubscriptionDto>
    {
        Task<SubscriptionResult> StartFreeTrailAsync(FreePlanSubscripeDto dto);
        Task CheckForExpiredSubscriptionsAsync(Guid userId);
        Task<OperationResult> ClientCanAddNewWarehouseAsync(Guid organizationId, Guid userId);
    }
}
