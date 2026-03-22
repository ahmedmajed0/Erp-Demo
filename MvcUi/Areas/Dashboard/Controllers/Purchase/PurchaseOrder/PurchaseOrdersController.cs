using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.ReferenceCodeCounter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Resources;
using Shared.DTOs.Purchase.PurchaseOrder;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseOrder
{
    [Area("Dashboard")]
    public class PurchaseOrdersController : DashboardController
    {
        private readonly ITaxService _taxService;
        private readonly IProductService _productService;
        private readonly ISupplierService _supplierService;
        private readonly IVwProductService _vwProductService;
        private readonly IWarehouseService _warehouseService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IReferenceCodeSequenceService _referenceCodeSequenceService;

        public PurchaseOrdersController(
            Serilog.ILogger logger,
            ITaxService taxService,
            IProductService productService,
            ISupplierService supplierService,
            IVwProductService vwProductService,
            IWarehouseService warehouseService,
            IPaymentTermService paymentTermService,
            IOrganizationService organizationService,
            IPurchaseOrderService purchaseOrderService,
            IReferenceCodeSequenceService referenceCodeSequenceService)
            : base(logger)
        {
            _taxService = taxService;
            _productService = productService;
            _supplierService = supplierService;
            _warehouseService = warehouseService;
            _vwProductService = vwProductService;
            _paymentTermService = paymentTermService;
            _purchaseOrderService = purchaseOrderService;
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
                var dto = new PurchaseOrderFormDto
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _productService.GetProductsForSelectionAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync(),
                };

                dto.PurchaseOrder.ReferenceCode = await _referenceCodeSequenceService.GenerateAsync(ReferenceCodeType.PurchaseOrder);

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

                var dto = new PurchaseOrderFormDto
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _productService.GetProductsForSelectionAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };

                dto.PurchaseOrder = await _purchaseOrderService.FindByIdAsync(id);
                // Set DefaultTaxId from the first item's tax (or most common tax)
                dto.PurchaseOrder.DefaultTaxId = dto.PurchaseOrder.Items.FirstOrDefault()?.TaxId;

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
                var dto = await _purchaseOrderService.GetPreviewAsync(id);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PurchaseOrderFormDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view
                dto.Warehouses = await _warehouseService.GetAllAsync();
                dto.Suppliers = await _supplierService.GetAllAsync();
                dto.Taxes = await _taxService.GetAllAsync();
                dto.PaymentTerms = await _paymentTermService.GetAllAsync();
                dto.Products = await _vwProductService.GetAllAsync();

                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _purchaseOrderService.SaveAsync(dto.PurchaseOrder, attachments, submitAction);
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
            dto.Suppliers = await _supplierService.GetAllAsync();
            dto.Taxes = await _taxService.GetAllAsync();
            dto.PaymentTerms = await _paymentTermService.GetAllAsync();
            dto.Products = await _productService.GetProductsForSelectionAsync();

            return View(nameof(Create), dto);
        }
    }
}
