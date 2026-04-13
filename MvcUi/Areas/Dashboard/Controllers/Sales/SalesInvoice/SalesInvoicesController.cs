using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Sales.Customer;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.CustomerPaymentVoucher;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.ViewModels.Sales.SalesInvoice;

namespace Ui.Areas.Dashboard.Controllers.Sales.SalesInvoice
{
    [Area("Dashboard")]
    public class SalesInvoicesController : DashboardController
    {
        private readonly ITaxService _taxService;
        private readonly ICustomerService _customerService;
        private readonly IWarehouseService _warehouseService;
        private readonly IVwProductService _vwProductService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ISalesInvoiceService _salesInvoiceService;
        public SalesInvoicesController(
            Serilog.ILogger logger,
            ITaxService taxService,
            ICustomerService customerService,
            IWarehouseService warehouseService,
            IVwProductService vwProductService,
            IPaymentTermService paymentTermService,
            ISalesInvoiceService salesInvoiceService)
            : base(logger)
        {
            _taxService = taxService;
            _customerService = customerService;
            _warehouseService = warehouseService;
            _vwProductService = vwProductService;
            _paymentTermService = paymentTermService;
            _salesInvoiceService = salesInvoiceService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new SalesInvoiceFormViewModel
            {
                Warehouses = await _warehouseService.GetAllAsync(),
                Customers = await _customerService.GetAllAsync(),
                Taxes = await _taxService.GetAllAsync(),
                Products = await _vwProductService.GetAllAsync(),
                PaymentTerms = await _paymentTermService.GetAllAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var viewModel = new SalesInvoiceFormViewModel
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Customers = await _customerService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _vwProductService.GetAllAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };


                viewModel.SalesInvoice = await _salesInvoiceService.FindWithDetailsByIdAsync(id);
                // Set DefaultTaxId from the first item's tax (or most common tax)
                viewModel.SalesInvoice.DefaultTaxId = viewModel.SalesInvoice.Items.FirstOrDefault()?.TaxId;

                return View(nameof(Create), viewModel);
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
                var preview = await _salesInvoiceService.GetPreviewAsync(id);

                var viewModel = new SalesInvoicePageViewModel
                {
                    Preview = preview,
                    CustomerPayment = new CustomerPaymentVoucherDto
                    {
                        SalesInvoiceIds = new List<Guid> { id },
                        CustomerId = preview.Invoice.CustomerId
                    }
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SalesInvoiceFormViewModel viewModel, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view 
                viewModel.Warehouses = await _warehouseService.GetAllAsync();
                viewModel.Customers = await _customerService.GetAllAsync();
                viewModel.Taxes = await _taxService.GetAllAsync();
                viewModel.PaymentTerms = await _paymentTermService.GetAllAsync();
                viewModel.Products = await _vwProductService.GetAllAsync();



                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), viewModel);
            }

            try
            {
                var result = await _salesInvoiceService.SaveAsync(viewModel.SalesInvoice, attachments, submitAction);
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
            viewModel.Warehouses = await _warehouseService.GetAllAsync();
            viewModel.Customers = await _customerService.GetAllAsync();
            viewModel.Taxes = await _taxService.GetAllAsync();
            viewModel.PaymentTerms = await _paymentTermService.GetAllAsync();
            viewModel.Products = await _vwProductService.GetAllAsync();

            return View(nameof(Create), viewModel);
        }
    }
}
