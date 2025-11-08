using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Tax;
using BL.Services.Tax;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Resources;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Tax;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Accounting.ChartOfAccount
{
    [Area("Dashboard")]
    public class ChartOfAccountsController : DashboardController
    {
        private readonly IChartOfAccountService _chartOfAccountService;
        public ChartOfAccountsController(
            IChartOfAccountService chartOfAccountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _chartOfAccountService = chartOfAccountService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var chartOfAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                return View(chartOfAccounts);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> ArchiveHistory()
        {
            try
            {
                var chartOfAccounts = await  _chartOfAccountService.GetArchiveHistoryAsync(CurrentOrganizationId);
                return View(chartOfAccounts);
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
                ChartOfAccountFormDto dto = new ChartOfAccountFormDto();
                dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                if (id == null)
                    return View(dto);

                dto.Account = await _chartOfAccountService.FindByIdAsync(id ?? Guid.Empty);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ChartOfAccountFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                if(dto.Account.ParentId == Guid.Empty)
                {
                    dto.Account.ParentId = null; // Ensure ParentId is null if not set
                }
                var result = await _chartOfAccountService.SaveAsync(dto.Account, CurrentOrganizationId, GuidUserId);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/ChartOfAccounts/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            dto.AllAccounts = await _chartOfAccountService.GetAllAsync(CurrentOrganizationId);
            return View(nameof(Details), dto);
        }

    }
}
