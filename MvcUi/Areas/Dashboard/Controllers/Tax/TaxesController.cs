using BL.Contracts.Services.Product;
using BL.Contracts.Services.Tax;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Product;
using Shared.DTOs.Tax;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Tax
{
    [Area("Dashboard")]
    public class TaxesController : DashboardController
    {
        private readonly ITaxService _taxService;
        public TaxesController(
            ITaxService taxService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _taxService = taxService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                TaxDto dto = new TaxDto();
                if (id == null)
                    return View(dto);

                dto = await _taxService.FindByIdAsync(id ?? Guid.Empty);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _taxService.DeleteAsync(id, GuidUserId);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(TaxDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _taxService.SaveAsync(dto, CurrentOrganizationId, GuidUserId);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/Units/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Details), dto);
        }
    }
}
