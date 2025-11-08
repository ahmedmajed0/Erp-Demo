using BL.Contracts.GeneralService.CMS;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Package;
using BL.Services.GeneralService.CMS;
using BL.Services.Organization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using Shared.DTOs.Package;
using System.Security.Claims;
using Ui.Controllers.Base;
using Serilog;
using System.Threading.Tasks;
using Ui.Areas.Dashboard.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Organization
{
    [Area("Dashboard")]
    [Authorize]
    public class OrganizationsController : OrganizationBaseController
    {
        private readonly Serilog.ILogger _logger;
        private readonly ICacheService _cacheService;
        private readonly IPlanFieldsService _packageFieldService;
        private readonly IOrganizationService _organizationService;
        private readonly IOrganizationSizeService _organizationSizeService;
        private readonly IOrganizationSectorService _organizationSectorService;
        public OrganizationsController(
            ICacheService cacheService,
            IPlanFieldsService packageFieldService,
            IOrganizationService organizationService,
            IOrganizationSizeService organizationSizeService,
            IOrganizationSectorService organizationSectorService,
            Serilog.ILogger logger)
            : base(logger, organizationService)
        {
            _logger = logger;
            _cacheService = cacheService;
            _packageFieldService = packageFieldService;
            _organizationService = organizationService;
            _organizationSizeService = organizationSizeService;
            _organizationSectorService = organizationSectorService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                //TempData["SuccessMessage"] = null;
                var organizations =await _organizationService.GetAllAsync(GuidUserId);
                return View(organizations);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                OrganizationFormDto dto = new OrganizationFormDto();
                if (id == null) return Redirect("/Subscription/New");

                dto.Organization = await _organizationService.FindByIdAsync(id ?? Guid.Empty);
                dto.OrganizationSizes = await _organizationSizeService.GetAllAsync();
                dto.OrganizationSectors = await _organizationSectorService.GetAllAsync();

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public IActionResult SwitchOrganization(Guid id)
        {
            try
            {
                // Verify access using session data (no database call)
                if (!HasAccessToOrganization(id, forceDbCheck: true))
                {
                    TempData["ErrorMessage"] = ErpResources.AccessDeniedToOrganization;
                    return RedirectToAction(nameof(Index));
                }

                SetCurrentOrganization(id);
                TempData["SuccessMessage"] = ErpResources.FacilityswitchedSuccessfully;

                return Redirect("~/Dashboard");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to switch organization to {OrganizationId}", id);
                TempData["ErrorMessage"] = ErpResources.FailureDuringFacilitySwitching;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(OrganizationFormDto dto, IFormFile file)
        {
            // check if someone tring to add new organization because it is only allowed from new subscription
            if(dto.Organization.Id == Guid.Empty) return Redirect("/Subscription/New");

            if (file?.Length == 0 || file == null)
            {
                // Remove file validation errors if no new file was selected
                ModelState.Remove("file");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                dto.OrganizationSizes = await _organizationSizeService.GetAllAsync();
                dto.OrganizationSectors = await _organizationSectorService.GetAllAsync();
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _organizationService.SaveAsync(dto.Organization, file, GuidUserId);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            dto.OrganizationSizes = await _organizationSizeService.GetAllAsync();
            dto.OrganizationSectors = await _organizationSectorService.GetAllAsync();
            return RedirectToAction(nameof(Details), dto);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result =await _organizationService.DeleteAsync(id, GuidUserId);
                if (result)
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.DeletedSuccessfully;
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }

            return RedirectToAction("Index");
        }
    }
}
