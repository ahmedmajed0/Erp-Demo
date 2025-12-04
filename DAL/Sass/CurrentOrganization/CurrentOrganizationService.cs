using DAL.Contracts.Sass.CurrentOrganization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace DAL.Sass.CurrentOrganization
{
    public class CurrentOrganizationService : ICurrentOrganizationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentOrganizationService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetCurrentOrganizationId()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
            {
                return Guid.NewGuid();
            }

            var orgIdStr = context.Session.GetString("CurrentOrganizationId");
            if (!string.IsNullOrWhiteSpace(orgIdStr) && Guid.TryParse(orgIdStr, out var orgId))
            {
                return orgId;
            }

            return Guid.NewGuid();
        }
    }
}
