using DAL.Contracts.Sass.Context;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Sass.Context
{
    public class RequestContextService : IRequestContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var context = _httpContextAccessor.HttpContext;

                var userIdStr = context?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrWhiteSpace(userIdStr) && Guid.TryParse(userIdStr, out var userId))
                    return userId;

                return Guid.Empty; // أو ترجع UnknownUser GUID ثابت
            }
        }

        public Guid OrganizationId
        {
            get
            {
                var context = _httpContextAccessor.HttpContext;

                var orgIdStr = context?.Session?.GetString("CurrentOrganizationId");

                if (!string.IsNullOrWhiteSpace(orgIdStr) && Guid.TryParse(orgIdStr, out var orgId))
                    return orgId;

                return Guid.Empty;
            }
        }
    }
}
