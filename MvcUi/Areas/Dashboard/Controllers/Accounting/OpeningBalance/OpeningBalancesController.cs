using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Accounting;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Resources;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Accounting.OpeningBalance.Account;
using Shared.DTOs.Accounting.OpeningBalance.Customer;
using Shared.DTOs.Accounting.OpeningBalance.Product;
using Shared.DTOs.Accounting.OpeningBalance.Supplier;

namespace Ui.Areas.Dashboard.Controllers.Accounting.OpeningBalance
{
    [Area("Dashboard")]
    public class OpeningBalancesController : Controller
    {
        private readonly IOpeningBalanceService _openingBalanceService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ICustomerService _customerService;
        private readonly ISupplierService _supplierService;
        private readonly IProductService _productService;
        private readonly IWarehouseService _warehouseService;
        public OpeningBalancesController(IOpeningBalanceService openingBalanceService, IChartOfAccountService chartOfAccountService, ICustomerService customerService, ISupplierService supplierService, IProductService productService, IWarehouseService warehouseService)
        {
            _openingBalanceService = openingBalanceService;
            _chartOfAccountService = chartOfAccountService;
            _customerService = customerService;
            _supplierService = supplierService;
            _productService = productService;
            _warehouseService = warehouseService;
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
                var result = await _openingBalanceService.AddCustomersOpeningBalancesEntryAsync(formDto.OpeningBalancesRequest);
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
                var result = await _openingBalanceService.AddSuppliersOpeningBalancesEntryAsync(formDto.OpeningBalancesRequest);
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


        public async Task<IActionResult> Products()
        {
            var formDto = new ProductOpeningBalancesFormDto
            {
                Warehouses = await _warehouseService.GetAllAsync(),
                Products = await _productService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };

            return View(formDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProducts(ProductOpeningBalancesFormDto formDto)
        {
            if (formDto?.OpeningBalancesRequest?.Items != null && formDto.OpeningBalancesRequest.Items.Any())
            {
                var duplicatesExist = formDto.OpeningBalancesRequest.Items
                    .Where(i => i.WarehouseId != Guid.Empty && i.ProductId != Guid.Empty)
                    .GroupBy(i => new { i.WarehouseId, i.ProductId })
                    .Any(g => g.Count() > 1);

                if (duplicatesExist)
                {
                    ModelState.AddModelError("OpeningBalancesRequest.Items", "Duplicate product in the same warehouse is not allowed.");
                }
            }

            if (!ModelState.IsValid)
            {
                // إعادة ملء الـ Lookup Data
                formDto.Warehouses = await _warehouseService.GetAllAsync();
                formDto.Products = await _productService.GetAllAsync();
                formDto.Accounts = await _chartOfAccountService.GetAllAsync();
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(formDto);
            }

            try
            {
                var result = await _openingBalanceService.AddProductsOpeningBalancesAsync(formDto.OpeningBalancesRequest);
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
            formDto.Warehouses = await _warehouseService.GetAllAsync();
            formDto.Products = await _productService.GetAllAsync();
            formDto.Accounts = await _chartOfAccountService.GetAllAsync();
            return View(formDto);
        }

        public async Task<IActionResult> Accounts()
        {
            var formDto = new AccountOpeningBalancesFormDto
            {
                Accounts = await _chartOfAccountService.GetAllAsync()
            };

            formDto.EquityAccounts = formDto.Accounts.Where(a => a.AccountCategory == AccountCategory.Equity);

            return View(formDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAccounts(AccountOpeningBalancesFormDto formDto)
        {
            if (!ModelState.IsValid)
            {
                formDto.Accounts = await _chartOfAccountService.GetAllAsync();
                formDto.EquityAccounts = formDto.Accounts.Where(a => a.AccountCategory == AccountCategory.Equity);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View("Accounts", formDto);
            }

            try
            {
                var result = await _openingBalanceService.AddAccountsOpeningBalancesAsync(formDto.OpeningBalancesRequest);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            formDto.Accounts = await _chartOfAccountService.GetAllAsync();
            formDto.EquityAccounts = formDto.Accounts.Where(a => a.AccountCategory == AccountCategory.Equity);
            return View("Accounts", formDto);
        }

    }
}
