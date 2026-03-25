using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.SupplierPaymentVoucher;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseInvoice;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseInvoice
{
    [Area("Dashboard")]
    public class PurchaseInvoicesController : DashboardController
    {
        private readonly ITaxService _taxService;
        private readonly IProductService _productService;
        private readonly ISupplierService _supplierService;
        private readonly IWarehouseService _warehouseService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public PurchaseInvoicesController(
            Serilog.ILogger logger,
            ITaxService taxService,
            IProductService productService,
            ISupplierService supplierService,
            IWarehouseService warehouseService,
            IPaymentTermService paymentTermService,
            IPurchaseInvoiceService purchaseInvoiceService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(logger)
        {
            _taxService = taxService;
            _productService = productService;
            _supplierService = supplierService;
            _warehouseService = warehouseService;
            _paymentTermService = paymentTermService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _referenceCodeSequenceService = referenceCodeSequenceService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var viewModel = new PurchaseInvoiceFormViewModel
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _productService.GetProductsForSelectionAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };

                return View(viewModel);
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

                var viewModel = new PurchaseInvoiceFormViewModel
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _productService.GetProductsForSelectionAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };

                viewModel.PurchaseInvoice = await _purchaseInvoiceService.FindByIdAsync(id);
                // Set DefaultTaxId from the first item's tax (or most common tax)
                viewModel.PurchaseInvoice.DefaultTaxId = viewModel.PurchaseInvoice.Items.FirstOrDefault()?.TaxId;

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
                var preview = await _purchaseInvoiceService.GetPreviewAsync(id);

                var viewModel = new PurchaseInvoicePageViewModel
                {
                    Preview = preview,
                    SupplierPaymentVoucher = new SupplierPaymentVoucherDto
                    {
                        PurchaseInvoiceIds = new List<Guid> { id },
                        SupplierId = preview.Invoice.SupplierId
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
        public async Task<IActionResult> Save(PurchaseInvoiceFormViewModel viewModel, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view 
                viewModel.Warehouses = await _warehouseService.GetAllAsync();
                viewModel.Suppliers = await _supplierService.GetAllAsync();
                viewModel.Taxes = await _taxService.GetAllAsync();
                viewModel.PaymentTerms = await _paymentTermService.GetAllAsync();
                viewModel.Products = await _productService.GetProductsForSelectionAsync();

                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), viewModel);
            }

            try
            {
                var result = await _purchaseInvoiceService.SaveAsync(viewModel.PurchaseInvoice, attachments, submitAction);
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
            viewModel.Suppliers = await _supplierService.GetAllAsync();
            viewModel.Taxes = await _taxService.GetAllAsync();
            viewModel.PaymentTerms = await _paymentTermService.GetAllAsync();
            viewModel.Products = await _productService.GetProductsForSelectionAsync();

            return View(nameof(Create), viewModel);
        }
    }
}
