using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.Permission
{
    public interface IPermissionCacheService
    {
        Task<List<string>> CacheUserPermissionsAsync(string userId, IList<string> roles);
        Task<bool> ClearCacheForAllUsers(Guid roleId);
        List<string> GetUserPermissionsFromCache(string userId);
    }
}
