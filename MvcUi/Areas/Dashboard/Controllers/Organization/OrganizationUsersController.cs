using BL.Contracts.GeneralService.Permission;
using BL.Contracts.Services.Organization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using Shared.GeneralModels.CMS;
using Shared.GeneralModels.Permissions;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Organization
{
    [Area("Dashboard")]
    public class OrganizationUsersController : DashboardController
    {
        private readonly IOrganizationUserService _organizationUserService;
        public OrganizationUsersController(
            IOrganizationUserService organizationUserService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _organizationUserService = organizationUserService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            return View(new OrganizationUserDto());
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var dto = await _organizationUserService.FindByIdAsync(id);
                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(OrganizationUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _organizationUserService.SaveAsync(dto);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Create), dto);
        }
    }
}
