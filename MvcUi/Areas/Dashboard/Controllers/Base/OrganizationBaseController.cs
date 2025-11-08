using BL.Contracts.Services.Organization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;
using Ui.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Base
{
    public class OrganizationBaseController : DashboardController
    {
        private readonly Serilog.ILogger _logger;
        private readonly IOrganizationService _organizationService;

        public OrganizationBaseController(Serilog.ILogger logger, IOrganizationService organizationService)
            : base(logger)
        {
            _logger = logger;
            _organizationService = organizationService;
        }

        // Session keys
        private const string CURRENT_ORG_KEY = "CurrentOrganizationId";
        private const string USER_ORGS_KEY = "UserOrganizations";
        private const string USER_ORGS_LOADED_KEY = "UserOrganizationsLoaded";




        protected bool HasOrganizationSelected => CurrentOrganizationId.HasValue;
        protected Guid? CurrentOrganizationId => GetCurrentOrganizationIdFromSession();
        protected List<Guid> UserOrganizations => GetUserOrganizationsFromSession().Result;

        private Guid? GetCurrentOrganizationIdFromSession()
        {
            // Get from session
            var orgIdString = HttpContext.Session.GetString(CURRENT_ORG_KEY);
            if (string.IsNullOrEmpty(orgIdString) || !Guid.TryParse(orgIdString, out Guid orgId))
            {
                return null;
            }

            // Verify user still has access to this organization
            if (!UserOrganizations.Contains(orgId))
            {
                // Remove invalid organization from session
                HttpContext.Session.Remove(CURRENT_ORG_KEY);
                _logger.Warning("User {UserId} lost access to organization {OrganizationId}", GuidUserId, orgId);
                return null;
            }

            return orgId;
        }

        private async Task<List<Guid>> GetUserOrganizationsFromSession()
        {
            // Check if already loaded in this session
            if (HttpContext.Session.GetString(USER_ORGS_LOADED_KEY) == "true")
            {
                var orgsJson1 = HttpContext.Session.GetString(USER_ORGS_KEY);
                if (!string.IsNullOrEmpty(orgsJson1))
                {
                    try
                    {
                        return JsonSerializer.Deserialize<List<Guid>>(orgsJson1) ?? new List<Guid>();
                    }
                    catch
                    {
                        // If deserialization fails, reload from database
                    }
                }
            }

            // Load from database only once per session
            var userOrgs = await _organizationService.GetUserOrganizationIdsAsync(GuidUserId);

            // Store in session
            var orgsJson = JsonSerializer.Serialize(userOrgs);
            HttpContext.Session.SetString(USER_ORGS_KEY, orgsJson);
            HttpContext.Session.SetString(USER_ORGS_LOADED_KEY, "true");

            return userOrgs;
        }

        protected void SetCurrentOrganization(Guid organizationId)
        {
            if (!UserOrganizations.Contains(organizationId))
            {
                throw new UnauthorizedAccessException("Access denied to this organization");
            }

            HttpContext.Session.SetString(CURRENT_ORG_KEY, organizationId.ToString());
            _logger.Information("User {UserId} switched to organization {OrganizationId}", GuidUserId, organizationId);
        }

        protected void ClearCurrentOrganization()
        {
            HttpContext.Session.Remove(CURRENT_ORG_KEY);
        }

        protected bool HasAccessToOrganization(Guid organizationId, bool forceDbCheck = false)
        {
            if (forceDbCheck)
            {
                RefreshUserOrganizations(); // Force reload from DB
            }
            return UserOrganizations.Contains(organizationId);
        }

        protected void RefreshUserOrganizations()
        {
            // Force reload from database
            HttpContext.Session.Remove(USER_ORGS_KEY);
            HttpContext.Session.Remove(USER_ORGS_LOADED_KEY);

            // This will trigger a reload on next access
            _ = UserOrganizations;
        }
    }
}
