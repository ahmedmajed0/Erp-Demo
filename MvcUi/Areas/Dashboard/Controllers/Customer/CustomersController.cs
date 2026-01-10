using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using BL.Services.Supplier;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Customer
{
    [Area("Dashboard")]
    public class CustomersController : DashboardController
    {
        private readonly ICustomerService _customerService;
        public CustomersController(
            ICustomerService customerService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _customerService = customerService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                CustomerFormDto dto = new CustomerFormDto();

                if (id != Guid.Empty && id != null)
                    dto = await _customerService.FindWithDetailsAsync(id.Value);

                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public IActionResult Create()
        {
            try
            {
                CustomerFormDto dto = new CustomerFormDto();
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
                var dto = await _customerService.FindWithDetailsAsync(id);
                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CustomerFormDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _customerService.SaveAsync(dto);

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
