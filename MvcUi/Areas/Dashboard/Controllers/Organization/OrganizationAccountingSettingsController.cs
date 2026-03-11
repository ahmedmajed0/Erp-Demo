using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Organization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using System;
using System.Linq;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Organization
{
    [Area("Dashboard")]
    public class OrganizationAccountingSettingsController : DashboardController
    {
        private readonly IOrganizationAccountingSettingService _settingService;
        private readonly IChartOfAccountService _chartOfAccountService;

        public OrganizationAccountingSettingsController(
            IOrganizationAccountingSettingService settingService,
            IChartOfAccountService chartOfAccountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _settingService = settingService;
            _chartOfAccountService = chartOfAccountService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dto = new OrganizationAccountingSettingFormDto();
                dto.Setting = await _settingService.GetOrganizationAccountingSettingsAsync();
                dto.Accounts = (await _chartOfAccountService.GetAllAsync()).ToList();
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(OrganizationAccountingSettingFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                dto.Accounts = (await _chartOfAccountService.GetAllAsync()).ToList();
                return View(nameof(Index), dto);
            }
            try
            {
                var result = await _settingService.SaveAsync(dto.Setting);
                if (result.Success)
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}