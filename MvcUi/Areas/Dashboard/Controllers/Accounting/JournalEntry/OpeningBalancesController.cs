using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Supplier;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Resources;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Customer;
using Shared.DTOs.Supplier;

namespace Ui.Areas.Dashboard.Controllers.Accounting.JournalEntry
{
    [Area("Dashboard")]
    public class OpeningBalancesController : Controller
    {
        private readonly IJournalEntryService _journalEntryService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ICustomerService _customerService;
        private readonly ISupplierService _supplierService;
        public OpeningBalancesController(IJournalEntryService journalEntryServic, IChartOfAccountService chartOfAccountService, ICustomerService customerService, ISupplierService supplierService)
        {
            _journalEntryService = journalEntryServic;
            _chartOfAccountService = chartOfAccountService;
            _customerService = customerService;
            _supplierService = supplierService;
        }
        public IActionResult Index()
        {
            return View();
        }

        // لإضافة رصيد افتتاحي للعملاء
        public async Task<IActionResult> Customers()
        {
            var formDto = new CustomerOpeningBalancesFormDto
            {
                Customers = await _customerService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };

            return View(formDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCustomers(CustomerOpeningBalancesFormDto formDto)
        {
            if (!ModelState.IsValid)
            {
                // إعادة ملء الـ Lookup Data
                formDto.Customers = await _customerService.GetAllAsync();
                formDto.Accounts = await _chartOfAccountService.GetAllAsync();
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(formDto);
            }

            try
            {
                var result = await _journalEntryService.AddCustomerOpeningBalanceEntryAsync(formDto.OpeningBalancesRequest);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }
                TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                // يفضل تعمل logging للـ exception
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            // إعادة ملء الـ Lookup Data في حالة الفشل
            formDto.Customers = await _customerService.GetAllAsync();
            formDto.Accounts = await _chartOfAccountService.GetAllAsync();
            return View(formDto);
        }


        public async Task<IActionResult> Suppliers()
        {
            var formDto = new SupplierOpeningBalancesFormDto
            {
                Suppliers = await _supplierService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };

            return View(formDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSuppliers(SupplierOpeningBalancesFormDto formDto)
        {
            if (!ModelState.IsValid)
            {
                // إعادة ملء الـ Lookup Data
                formDto.Suppliers = await _supplierService.GetAllAsync();
                formDto.Accounts = await _chartOfAccountService.GetAllAsync();
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(formDto);
            }

            try
            {
                var result = await _journalEntryService.AddSupplierOpeningBalanceEntryAsync(formDto.OpeningBalancesRequest);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }
                TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                // يفضل تعمل logging للـ exception
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            // إعادة ملء الـ Lookup Data في حالة الفشل
            formDto.Suppliers = await _supplierService.GetAllAsync();
            formDto.Accounts = await _chartOfAccountService.GetAllAsync();
            return View(formDto);
        }

    }
}
