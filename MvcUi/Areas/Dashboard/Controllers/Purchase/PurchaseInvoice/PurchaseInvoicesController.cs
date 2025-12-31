using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using BL.Services.Purchase.PurchaseInvoice;
using BL.Services.Purchase.PurchaseReturn;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseInvoice
{
    [Area("Dashboard")]
    public class PurchaseInvoicesController : DashboardController
    {
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        private readonly IVwPurchaseInvoiceService _vwPurchaseInvoiceService;
        private readonly IPurchaseReturnUsageService _purchaseReturnUsageService;
        private readonly IWarehouseService _warehouseService;
        private readonly ISupplierService _supplierService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;
        private readonly IVwProductService _vwProductService;
        private readonly IOrganizationService _organizationService;
        public PurchaseInvoicesController(
            IPurchaseInvoiceService purchaseInvoiceService,
            IVwPurchaseInvoiceService vwPurchaseInvoiceService,
            IPurchaseReturnUsageService purchaseReturnUsageService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ISupplierService supplierService,
            ITaxService taxService,
            IPaymentTermService paymentTermService,
            IVwProductService vwProductService,
            IOrganizationService organizationService,
            IChartOfAccountService chartOfAccountService,
            IVwSupplierPaymentDetailService vwSupplierPaymentDetailService)
            : base(logger)
        {
            _vwPurchaseInvoiceService = vwPurchaseInvoiceService;
            _purchaseInvoiceService = purchaseInvoiceService;
            _purchaseReturnUsageService = purchaseReturnUsageService;
            _warehouseService = warehouseService;
            _supplierService = supplierService;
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

        public async Task<IActionResult> Details(Guid? id)
        {
            try
            {
                var dto = new PurchaseInvoiceFormDto
                {
                    Warehouses = await _warehouseService.GetAllAsync(),
                    Suppliers = await _supplierService.GetAllAsync(),
                    Taxes = await _taxService.GetAllAsync(),
                    Products = await _vwProductService.GetAllAsync(),
                    PaymentTerms = await _paymentTermService.GetAllAsync()
                };


                if (id != null)
                {
                    dto.PurchaseInvoice = await _purchaseInvoiceService.FindWithDetailsAsync(id.Value);
                    // Set DefaultTaxId from the first item's tax (or most common tax)
                    dto.PurchaseInvoice.DefaultTaxId = dto.PurchaseInvoice.Items.FirstOrDefault(x => x.TaxId.HasValue)?.TaxId;
                }

                else
                    dto.PurchaseInvoice.ReferenceCode = await _purchaseInvoiceService.GenerateNextReferenceCodeAsync();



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
                PurchaseInvoicePreviewDto dto = new PurchaseInvoicePreviewDto();

                dto.InvoiceDetails = await _vwPurchaseInvoiceService.GetInvoiceDetailsAsync(id);

                //data for payment
                dto.SupplierPayments = await _vwSupplierPaymentDetailService.GetByPurchaseInvoiceIdAsync(id);
                dto.PurchaseReturnUsages = await _purchaseReturnUsageService.GetUsagesByInvoiceAsync(id);

                dto.SupplierPaymentVoucher.PurchaseInvoiceIds.Add(dto.InvoiceDetails.Invoice.PurchaseInvoiceId);
                dto.SupplierPaymentVoucher.SupplierId = dto.InvoiceDetails.Invoice.SupplierId;
                dto.SupplierPaymentVoucher.OrganizationId = dto.InvoiceDetails.Invoice.OrganizationId;


                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PurchaseInvoiceFormDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                var result = await _purchaseInvoiceService.PurchaseInvoiceHandlerAsync(dto.PurchaseInvoice, attachments, submitAction);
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
