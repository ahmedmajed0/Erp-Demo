using BL.Contracts.Services.Customer;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Customer;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Customer
{
    [Area("Dashboard")]
    public class CustomersController : DashboardController
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerStatementService _customerStatementService;
        public CustomersController(
            ICustomerService customerService,
            ICustomerStatementService customerStatementService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _customerService = customerService;
            _customerStatementService = customerStatementService;
        }
        public IActionResult Index()
        {
            return View();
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

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _customerStatementService.GetCustomerStatementAsync(id);
                return View(dto);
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
