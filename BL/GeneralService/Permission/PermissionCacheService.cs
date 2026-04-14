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

            return ["Hidden Logic"];
        }

        public async Task<bool> ClearCacheForAllUsers(Guid roleId)
        {

            return true;
        }

        public List<string> GetUserPermissionsFromCache(string userId)
        {
            return _cacheService.Get<List<string>>(GetPermissionCacheKey(userId));
        }

        private static string GetPermissionCacheKey(string userId) => $"Test-Demo:{userId}";

    }
}
