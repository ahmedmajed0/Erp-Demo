using BL.Contracts.Services.Sales.Customer;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.Customer;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Sales.Customer
{
    [Area("Dashboard")]
    public class CustomersController : DashboardController
    {
        private readonly ICustomerService _customerService;
        private readonly ICustomerBalanceQueryService _customerBalanceQueryService;
        public CustomersController(
            Serilog.ILogger logger,
            ICustomerService customerService,
            ICustomerBalanceQueryService customerBalanceQueryService)
            : base(logger)
        {
            _customerService = customerService;
            _customerBalanceQueryService = customerBalanceQueryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            try
            {
                CustomerDto dto = new CustomerDto();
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
                var dto = await _customerService.FindByIdAsync(id);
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
                var dto = new CustomerOverviewDto
                {
                    CustomerWithBalance = await _customerBalanceQueryService.GetCustomerWithBalanceByIdAsync(id),
                    FinancialSummary = await _customerBalanceQueryService.GetFinancialSummaryAsync(id)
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
        public async Task<IActionResult> Save(CustomerDto dto)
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
                    TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Create), dto);
        }
    }
}
