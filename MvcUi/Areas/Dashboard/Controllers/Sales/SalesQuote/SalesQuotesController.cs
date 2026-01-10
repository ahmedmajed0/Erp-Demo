using BL.Contracts.Services.Customer;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Sales.SalesQuote;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Sales.SalesQuote;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Sales.SalesQuote
{
    [Area("Dashboard")]
    public class SalesQuotesController : DashboardController
    {
        private readonly ISalesQuoteService _salesQuoteService;
        private readonly IVwPurchaseOrderDetailService _vwPurchaseOrderDetailService;
        private readonly ISalesQuoteQueryService _queryService;
        private readonly IWarehouseService _warehouseService;
        private readonly ICustomerService _customerService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        private readonly IVwProductService _vwProductService;
        private readonly IOrganizationService _organizationService;
        public SalesQuotesController(
            ISalesQuoteService salesQuoteService,
            IVwPurchaseOrderDetailService vwPurchaseOrderDetailService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ICustomerService customerService,
            ITaxService taxService,
            IPaymentTermService paymentTermService,
            IVwProductService vwProductService,
            IOrganizationService organizationService,
            ISalesQuoteQueryService queryService)
            : base(logger)
        {
            _salesQuoteService = salesQuoteService;
            _vwPurchaseOrderDetailService = vwPurchaseOrderDetailService;
            _warehouseService = warehouseService;
            _customerService = customerService;
            _taxService = taxService;
            _paymentTermService = paymentTermService;
            _vwProductService = vwProductService;
            _organizationService = organizationService;
            _queryService = queryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            var dto = new SalesQuoteFormDto
            {
                Warehouses = await _warehouseService.GetAllAsync(),
                Customers = await _customerService.GetAllAsync(),
                Taxes = await _taxService.GetAllAsync(),
                Products = await _vwProductService.GetAllAsync(),
                PaymentTerms = await _paymentTermService.GetAllAsync()
            };

            dto.SalesQuote.ReferenceCode = await _salesQuoteService.GenerateNextReferenceCodeAsync();

            return View(dto);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                var dto = new SalesQuoteFormDto
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Customers = await _customerService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _vwProductService.GetAllAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };


                dto.SalesQuote = await _salesQuoteService.FindWithDetailsAsync(id.Value);
                // Set DefaultTaxId from the first item's tax (or most common tax)
                dto.SalesQuote.DefaultTaxId = dto.SalesQuote.Items.FirstOrDefault()?.TaxId;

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
                var dto = await _queryService.GetSalesQuotePreviewAsync(id);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SalesQuoteFormDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                var result = await _salesQuoteService.SalesQuoteHandlerAsync(dto.SalesQuote, attachments, submitAction);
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
