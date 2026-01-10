using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Sales.SalesInvoice;
using Shared.DTOs.Sales.SalesQuote;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Sales.SalesInvoice
{
    [Area("Dashboard")]
    public class SalesInvoicesController : DashboardController
    {
        private readonly ISalesInvoiceService _salesInvoiceService;
        private readonly ISalesInvoiceQueryService _salesInvoiceQueryService;
        private readonly IVwPurchaseInvoiceService _vwPurchaseInvoiceService;
        private readonly IPurchaseReturnUsageService _purchaseReturnUsageService;
        private readonly IWarehouseService _warehouseService;
        private readonly ICustomerService _customerService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;
        private readonly IVwProductService _vwProductService;
        private readonly IOrganizationService _organizationService;
        public SalesInvoicesController(
            ISalesInvoiceService salesInvoiceService,
            ISalesInvoiceQueryService salesInvoiceQueryService,
            IVwPurchaseInvoiceService vwPurchaseInvoiceService,
            IPurchaseReturnUsageService purchaseReturnUsageService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ICustomerService customerService,
            ITaxService taxService,
            IPaymentTermService paymentTermService,
            IVwProductService vwProductService,
            IOrganizationService organizationService,
            IChartOfAccountService chartOfAccountService,
            IVwSupplierPaymentDetailService vwSupplierPaymentDetailService)
            : base(logger)
        {
            _vwPurchaseInvoiceService = vwPurchaseInvoiceService;
            _salesInvoiceQueryService = salesInvoiceQueryService;
            _salesInvoiceService = salesInvoiceService;
            _purchaseReturnUsageService = purchaseReturnUsageService;
            _warehouseService = warehouseService;
            _customerService = customerService;
            _taxService = taxService;
            _paymentTermService = paymentTermService;
            _vwProductService = vwProductService;
            _organizationService = organizationService;
            _chartOfAccountService = chartOfAccountService;
            _vwSupplierPaymentDetailService = vwSupplierPaymentDetailService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            var dto = new SalesInvoiceFormDto
            {
                Warehouses = await _warehouseService.GetAllAsync(),
                Customers = await _customerService.GetAllAsync(),
                Taxes = await _taxService.GetAllAsync(),
                Products = await _vwProductService.GetAllAsync(),
                PaymentTerms = await _paymentTermService.GetAllAsync()
            };

            dto.SalesInvoice.ReferenceCode = await _salesInvoiceService.GenerateNextReferenceCodeAsync();

            return View(dto);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var dto = new SalesInvoiceFormDto
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Customers = await _customerService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _vwProductService.GetAllAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };


                dto.SalesInvoice = await _salesInvoiceService.FindWithDetailsAsync(id);
                // Set DefaultTaxId from the first item's tax (or most common tax)
                dto.SalesInvoice.DefaultTaxId = dto.SalesInvoice.Items.FirstOrDefault()?.TaxId;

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
                var dto = await _salesInvoiceQueryService.GetSalesInvoicePreviewAsync(id);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SalesInvoiceFormDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view 
                dto.Warehouses = await _warehouseService.GetAllAsync();
                dto.Customers = await _customerService.GetAllAsync();
                dto.Taxes = await _taxService.GetAllAsync();
                dto.PaymentTerms = await _paymentTermService.GetAllAsync();
                dto.Products = await _vwProductService.GetAllAsync();



                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _salesInvoiceService.SalesInvoiceHandlerAsync(dto.SalesInvoice, attachments, submitAction);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = result.Message ?? NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            // If we reach here, something failed; repopulate lookup data before redisplaying form
            dto.Warehouses = await _warehouseService.GetAllAsync();
            dto.Customers = await _customerService.GetAllAsync();
            dto.Taxes = await _taxService.GetAllAsync();
            dto.PaymentTerms = await _paymentTermService.GetAllAsync();
            dto.Products = await _vwProductService.GetAllAsync();

            return View(nameof(Create), dto);
        }
    }
}
