using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Tax;
using Ui.Areas.Client.Controllers.Base;

using System;
using System.Linq;
using System.Threading.Tasks;

namespace Ui.Areas.Dashboard.Controllers.Tax
{
    [Area("Dashboard")]
    public class TaxesController : DashboardController
    {
        private readonly ITaxService _taxService;
        private readonly IChartOfAccountService _chartOfAccountService;
        public TaxesController(
            ITaxService taxService,
            IChartOfAccountService chartOfAccountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _taxService = taxService;
            _chartOfAccountService = chartOfAccountService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var dto = new TaxFormDto();
                dto.TaxesAccounts = (await _chartOfAccountService.GetTaxesAccountsAsync()).ToList();
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var dto = new TaxFormDto();
                dto.TaxesAccounts = (await _chartOfAccountService.GetTaxesAccountsAsync()).ToList();
                dto.Tax = await _taxService.FindByIdAsync(id);
                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TaxFormDto dto)
        {

            if (dto.Tax != null && !dto.Tax.AllowAccountOverride)
            {
                ModelState.Remove("Tax.AccountId");
                dto.Tax.AccountId = Guid.Empty;
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                dto.TaxesAccounts = (await _chartOfAccountService.GetTaxesAccountsAsync()).ToList();
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _taxService.SaveAsync(dto.Tax);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            dto.TaxesAccounts = (await _chartOfAccountService.GetTaxesAccountsAsync()).ToList();
            return View(nameof(Create), dto);
        }
    }
}
