using BL.Contracts.Services.Base;
using Domains.Entities;
using Shared.DTOs.Subscription;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.Services.Subscription
{
    public interface ISubscriptionService : IBaseService<TbSubscription, SubscriptionDto>
    {
        Task<SubscriptionResult> StartFreeTrailAsync(FreePlanSubscripeDto dto);
        Task CheckForExpiredSubscriptionsAsync(Guid userId);
        Task<OperationResult> ClientCanAddNewWarehouseAsync(Guid organizationId, Guid userId);
    }
}
