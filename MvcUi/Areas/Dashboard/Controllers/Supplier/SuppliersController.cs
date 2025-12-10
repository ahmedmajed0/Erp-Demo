using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Supplier;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Supplier
{
    [Area("Dashboard")]
    public class SuppliersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        public SuppliersController(
            ISupplierService supplierService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _supplierService = supplierService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                SupplierFormDto dto = new SupplierFormDto();

                if (id != Guid.Empty && id != null)
                    dto = await _supplierService.FindWithDetailsAsync(id.Value);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SupplierFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _supplierService.SaveAsync(dto);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Details), dto);
        }
    }
}
