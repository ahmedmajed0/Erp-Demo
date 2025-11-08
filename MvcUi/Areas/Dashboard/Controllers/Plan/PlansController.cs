using BL.Contracts.Services.Package;
using BL.Services.Package;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Package;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Plan
{
    [Area("Dashboard")]
    public class PlansController : DashboardController
    {
        private readonly IPlanService _packageService;
        private readonly IPlanFieldsService _packageFieldService;
        public PlansController(IPlanService packageService,
            IPlanFieldsService packageFieldService,
            Serilog.ILogger logger)
            :base(logger) 
        {
            _packageService = packageService;
            _packageFieldService = packageFieldService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var packages = await _packageService.GetAllAsync();
                return View(packages);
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
                PlansWithFieldsDto dto = new PlansWithFieldsDto();
                if (id == null)
                    return View(dto);

                dto.Plan = await _packageService.FindByIdAsync(id ?? Guid.Empty);
                dto.PlanFields = (await _packageFieldService.GetFieldsByPackageIdAsync(id ?? Guid.Empty)).ToList();
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _packageService.DeleteAsync(id , GuidUserId);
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
        public async Task<IActionResult> Save(PlansWithFieldsDto dto)
        {
            if(!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await  _packageService.SaveAsync(dto, GuidUserId);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction("Index");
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
