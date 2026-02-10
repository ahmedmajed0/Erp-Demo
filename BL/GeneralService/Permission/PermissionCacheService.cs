using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.Permission;
using BL.Contracts.GeneralService.RoleManagement;
using BL.GeneralService.CMS;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.GeneralService.Permission
{
    public class PermissionCacheService : IPermissionCacheService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IRoleManagementService _roleManagementService;
        private readonly ICacheService _cacheService;

        private const int CacheExpirationMinutes = 5; // Reduced from 15 for better consistency

        public PermissionCacheService(RoleManager<ApplicationRole> roleManager,
            IRoleManagementService roleManagementService,
            ICacheService cacheService)
        {
            _roleManagementService = roleManagementService;
            _roleManager = roleManager;
            _cacheService = cacheService;
            //_cache = cache;
        }
        //New for Permissions
        public async Task<List<string>> CacheUserPermissionsAsync(string userId, IList<string> roles)
        {
            var permissions = new List<string>();

            foreach (var roleName in roles)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) continue;

                var roleClaims = await _roleManager.GetClaimsAsync(role);
                permissions.AddRange(
                    roleClaims.Where(c => c.Type == "Permission")
                             .Select(c => c.Value)
                );
            }

            var distinctPermissions = permissions.Distinct().ToList();
            var cacheKey = GetPermissionCacheKey(userId);
            _cacheService.Set(cacheKey, distinctPermissions, TimeSpan.FromMinutes(CacheExpirationMinutes));
            // _cache.Set($"user-permissions:{userId}", distinctPermissions, TimeSpan.FromMinutes(15));

            return distinctPermissions;
        }

        public async Task<bool> ClearCacheForAllUsers(Guid roleId)
        {
            var role = await _roleManagementService.GetRoleByIdAsync(roleId);
            var usersInRole = await _roleManagementService.GetUsersInRoleAsync(role.Name);

            foreach (var user in usersInRole)
            {
                _cacheService.Remove(GetPermissionCacheKey(user.ToString()));
                //_cache.Remove($"user-permissions:{user.Id}");
            }

            return true;
        }

        public List<string> GetUserPermissionsFromCache(string userId)
        {
            return _cacheService.Get<List<string>>(GetPermissionCacheKey(userId));
        }

        private static string GetPermissionCacheKey(string userId) => $"user-permissions:{userId}";

    }
}
