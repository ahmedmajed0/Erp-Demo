using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using BL.Services.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.StaticClasses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Attachment;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseOrder;
using System.IO;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseOrder
{
    [Area("Dashboard")]
    public class PurchaseOrdersController : DashboardController
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IVwPurchaseOrderDetailService _vwPurchaseOrderDetailService;
        private readonly IPurchaseOrderQueryService _purchaseOrderQueryService;
        private readonly IWarehouseService _warehouseService;
        private readonly ISupplierService _supplierService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        private readonly IVwProductService _vwProductService;
        private readonly IOrganizationService _organizationService;
        public PurchaseOrdersController(
            IPurchaseOrderService purchaseOrderService,
            IVwPurchaseOrderDetailService vwPurchaseOrderDetailService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ISupplierService supplierService,
            ITaxService taxService,
            IPaymentTermService paymentTermService,
            IVwProductService vwProductService,
            IOrganizationService organizationService,
            IPurchaseOrderQueryService purchaseOrderQueryService)
            : base(logger)
        {
            _purchaseOrderService = purchaseOrderService;
            _vwPurchaseOrderDetailService = vwPurchaseOrderDetailService;
            _warehouseService = warehouseService;
            _supplierService = supplierService;
            _taxService = taxService;
            _paymentTermService = paymentTermService;
            _vwProductService = vwProductService;
            _organizationService = organizationService;
            _purchaseOrderQueryService = purchaseOrderQueryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                var dto = new PurchaseOrderFormDto 
                { 
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _vwProductService.GetAllAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };


                if (id != null)
                {
                    dto.PurchaseOrder = await _purchaseOrderService.FindWithDetailsAsync(id.Value);
                    // Set DefaultTaxId from the first item's tax (or most common tax)
                    dto.PurchaseOrder.DefaultTaxId = dto.PurchaseOrder.Items.FirstOrDefault(x => x.TaxId.HasValue)?.TaxId;
                }

                else
                    dto.PurchaseOrder.ReferenceCode = await _purchaseOrderService.GenerateNextReferenceCodeAsync();



                return View(dto);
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
                var dto = await _purchaseOrderQueryService.GetPurchaseOrderePreviewAsync(id);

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
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _purchaseOrderService.PurchaseOrderHandlerAsync(dto.PurchaseOrder, attachments, submitAction);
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
            dto.Products = await _vwProductService.GetAllAsync();

            return View(nameof(Details), dto);
        }
    }
}
