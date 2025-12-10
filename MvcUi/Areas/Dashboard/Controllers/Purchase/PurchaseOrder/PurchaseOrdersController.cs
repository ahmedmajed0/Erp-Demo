using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseOrder;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseOrder
{
    [Area("Dashboard")]
    public class PurchaseOrdersController : DashboardController
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IWarehouseService _warehouseService;
        private readonly ISupplierService _supplierService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        public PurchaseOrdersController(
            IPurchaseOrderService purchaseOrderService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ISupplierService supplierService,
            ITaxService taxService,
            IPaymentTermService paymentTermService)
            : base(logger)
        {
            _purchaseOrderService = purchaseOrderService;
            _warehouseService = warehouseService;
            _supplierService = supplierService;
            _taxService = taxService;
            _paymentTermService = paymentTermService;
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
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };

                if (id != null)
                    dto.PurchaseOrder = await _purchaseOrderService.FindWithDetailsAsync(id.Value);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PurchaseOrderFormDto dto, PurchaseOrderAction submitAction)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lookup data before returning the view
                dto.Warehouses = await _warehouseService.GetAllAsync();
                dto.Suppliers = await _supplierService.GetAllAsync();

                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _purchaseOrderService.PurchaseOrderHandlerAsync(dto.PurchaseOrder, submitAction);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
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

            return View(nameof(Details), dto);
        }
    }
}
