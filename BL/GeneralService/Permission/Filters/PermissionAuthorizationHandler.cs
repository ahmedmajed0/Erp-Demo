using BL.Contracts.GeneralService.Permission;
using Domains.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BL.GeneralService.Permission.Filters
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionCacheService _permissionCacheService;
        private readonly UserManager<ApplicationUser> _userManager;
        public PermissionAuthorizationHandler(
            IPermissionCacheService permissionCacheService,
            UserManager<ApplicationUser> userManager)
        {
            _permissionCacheService = permissionCacheService;
            _userManager = userManager;
        }
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context?.User?.Identity?.IsAuthenticated != true)
            {
                SetUnauthorizedResult(context, "User not authenticated");
                return;
            }

            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                SetUnauthorizedResult(context, "User ID not found in claims");
                return;
            }

            // 1. Check cache first
            var cachedPermissions = _permissionCacheService.GetUserPermissionsFromCache(userId);
            if (cachedPermissions != null && cachedPermissions.Contains(requirement.Permission))
            {
                context.Succeed(requirement);
                return;
            }

            // 2. Fallback to DB if cache miss
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            var roles = await _userManager.GetRolesAsync(user);
            var permissions = await _permissionCacheService.CacheUserPermissionsAsync(userId, roles);

            if (permissions.Contains(requirement.Permission))
                context.Succeed(requirement);
        }

        private void SetUnauthorizedResult(AuthorizationHandlerContext context, string message)
        {
            context.Fail();

            // For API controllers, this will be handled by your global exception filter
            // If you need direct response control, consider using an AuthorizationFilter
            if (context.Resource is HttpContext httpContext)
            {
                httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                httpContext.Items["PermissionFailure"] = message;
            }
        }
    }
    
}
