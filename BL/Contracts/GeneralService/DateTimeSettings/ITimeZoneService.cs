using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.DateTimeSettings
{
    public interface ITimeZoneService
    {
        Task<TimeZoneInfo> GetOrganizationTimeZoneAsync(Guid organizationId);
        Task<string> GetOrganizationTimeZoneIdAsync(Guid organizationId);
        void ClearCache(Guid organizationId);
    }
}
