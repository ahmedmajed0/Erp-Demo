using BL.Contracts.Services.Purchase.Supplier;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.Supplier;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.Supplier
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

        public IActionResult Create()
        {
            try
            {
                SupplierDto dto = new SupplierDto();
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
                var dto = await _supplierService.FindByIdAsync(id);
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
                var dto = new SupplierStatementDto
                {
                    Supplier = await _supplierService.GetSupplierWithBalanceByIdAsync(id),
                    FinancialSummary = await _supplierService.GetFinancialSummaryAsync(id)
                };
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SupplierDto dto)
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
