using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using BL.Services.Customer;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Supplier
{
    [Area("Dashboard")]
    public class SuppliersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        private readonly ISupplierStatementService _supplierStatementService;
        public SuppliersController(
            ISupplierService supplierService,
            Serilog.ILogger logger,
            ISupplierStatementService supplierStatementService)
            : base(logger)
        {
            _supplierService = supplierService;
            _supplierStatementService = supplierStatementService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            try
            {
                SupplierFormDto dto = new SupplierFormDto();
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
                var dto = await _supplierService.FindWithDetailsAsync(id);
                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _supplierStatementService.GetSupplierStatementAsync(id);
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
                return View(nameof(Create), dto);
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

            return View(nameof(Create), dto);
        }
    }
}
