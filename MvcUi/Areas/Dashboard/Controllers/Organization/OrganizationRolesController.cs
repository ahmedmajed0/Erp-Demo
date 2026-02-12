using BL.Contracts.GeneralService.Permission;
using BL.Contracts.Services.PaymentTerm;
using BL.Services.PaymentTerm;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.GeneralModels.CMS;
using Shared.GeneralModels.Permissions;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Organization
{
    [Area("Dashboard")]
    public class OrganizationRolesController : DashboardController
    {
        private readonly IOrganizationPermissionService _rolePermissionService;
        private readonly IPermissionCacheService _cachePermissionService;
        public OrganizationRolesController(
            IOrganizationPermissionService rolePermissionService,
            IPermissionCacheService cachePermissionService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _rolePermissionService = rolePermissionService;
            _cachePermissionService = cachePermissionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            var dto = new PermissionFormDto
            {
                RoleClaims = OrganizationPermissions.GenerateAllPermissions()
                    .Select(p => new CheckBoxDto { DisplayValue = p })
                    .ToList()
            };

            return View(dto);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var dto = await _rolePermissionService.GetRoleWithPermissions(id);
                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PermissionFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _rolePermissionService.SaveRoleWithPermissions(dto);
                if (result.Success)
                {
                    // Clear cache for ALL users who have this role
                    await _cachePermissionService.ClearCacheForAllUsers(dto.RoleId);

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
