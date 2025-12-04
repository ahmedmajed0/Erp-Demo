using Microsoft.AspNetCore.Mvc;
using Resources;
using Resources.Enumerations;
using System.Globalization;
using System.Security.Claims;

namespace Ui.Areas.Client.Controllers.Base
{
    [Area("Client")]
    public class DashboardController : Controller
    {
        private readonly Serilog.ILogger _logger;

        public DashboardController(Serilog.ILogger logger)
        {
            _logger = logger;
        }
        protected string? UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        protected Guid GuidUserId =>
       Guid.TryParse(UserId, out var guid) ? guid : Guid.NewGuid();

        protected Guid CurrentOrganizationId =>
        HttpContext.Session.GetString("CurrentOrganizationId") != null
        ? Guid.Parse(HttpContext.Session.GetString("CurrentOrganizationId"))
        : Guid.NewGuid();


        internal RedirectResult HandleException(Exception ex)
        {
            _logger.Error(ex, "An error occurred while processing your request.", ex.Message);
            return Redirect("~/Home/Error");
        }

        internal RedirectResult HandleException(string redirectURl, Exception ex)
        {
            _logger.Error(ex, "An error occurred while processing your request.", ex.Message);
            TempData["ErrorMessage"] = NotifiAndAlertsResources.Error;
            return Redirect(redirectURl);
        }

        protected string GetResource<T>(string resourceKey)
        {
            var userLanguage = Request.Headers["x-language"].ToString().ToLower();
            if (string.IsNullOrEmpty(userLanguage))
            {
                userLanguage = "ar-EG";
            }

            var language = userLanguage.StartsWith("ar", StringComparison.OrdinalIgnoreCase)
                ? Language.Arabic
                : Language.English;

            var cultureName = ResourceManager.GetCultureName(language) ?? "ar-EG";
            var culture = CultureInfo.GetCultureInfo(cultureName);

            // 🔥 This line makes resource manager actually pick correct .resx file
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.CurrentCulture = culture;

            return nameof(T) switch
            {
                "ActionsResources" => ActionsResources.ResourceManager.GetString(resourceKey, culture),
                "FormResources" => FormResources.ResourceManager.GetString(resourceKey, culture),
                "GeneralResources" => GeneralResources.ResourceManager.GetString(resourceKey, culture),
                "GeneralUIResources" => GeneralUIResources.ResourceManager.GetString(resourceKey, culture),
                "NotifiAndAlertsResources" => NotifiAndAlertsResources.ResourceManager.GetString(resourceKey, culture),
                "UserResources" => UserResources.ResourceManager.GetString(resourceKey, culture),
                "ValidationResources" => ValidationResources.ResourceManager.GetString(resourceKey, culture),
                _ => resourceKey
            };
        }

    }
}
