using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.Services.Subscription;
using Common.Enumerations.Identity;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;

namespace BL.GeneralService.UserManagement
{
    public class AuthRedirectService : IAuthRedirectService
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthRedirectService(
            ISubscriptionService subscriptionService,
            UserManager<ApplicationUser> userManager)
        {
            _subscriptionService = subscriptionService;
            _userManager = userManager;
        }

        public async Task<string> GetRedirectUrlAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (await _userManager.IsInRoleAsync(user, RoleType.SystemAdmin))
            {
                return "/Dashboard/Admin";
            }

            if (await _userManager.IsInRoleAsync(user, RoleType.Tenant))
            {
                await _subscriptionService.CheckForExpiredSubscriptionsAsync(userId);
                return "/Dashboard/Organizations";
            }
            //here i will add check for the client user if to update also the expired subscription with evey login process
            await _subscriptionService.CheckForExpiredSubscriptionsAsync(userId);

            return "/Dashboard/Organizations/Index";
        }
    }
}
