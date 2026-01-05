using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Warehouse;
using BL.Services.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseReturn;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseReturn
{
    [Area("Dashboard")]
    public class PurchaseReturnsController : DashboardController
    {
        private readonly IPurchaseReturnService _purchaseReturnService;
        private readonly IVwPurchaseInvoiceService _vwPurchaseInvoiceService;
        private readonly IWarehouseService _warehouseService;
        private readonly ISupplierService _supplierService;
        private readonly IPaymentTermService _paymentTermService;
        private readonly ITaxService _taxService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;
        private readonly IVwProductService _vwProductService;
        private readonly IOrganizationService _organizationService;
        private readonly IPurchaseReturnQueryService _purchaseReturnQueryService;
        public PurchaseReturnsController(
            IVwPurchaseInvoiceService vwPurchaseInvoiceService,
            IPurchaseReturnService purchaseReturnService,
            Serilog.ILogger logger,
            IWarehouseService warehouseService,
            ISupplierService supplierService,
            ITaxService taxService,
            IPaymentTermService paymentTermService,
            IVwProductService vwProductService,
            IOrganizationService organizationService,
            IChartOfAccountService chartOfAccountService,
            IVwSupplierPaymentDetailService vwSupplierPaymentDetailService,
            IPurchaseReturnQueryService purchaseReturnQueryService)
            : base(logger)
        {
            _vwPurchaseInvoiceService = vwPurchaseInvoiceService;
            _purchaseReturnService = purchaseReturnService;
            _warehouseService = warehouseService;
            _supplierService = supplierService;
            _taxService = taxService;
            _paymentTermService = paymentTermService;
            _vwProductService = vwProductService;
            _organizationService = organizationService;
            _chartOfAccountService = chartOfAccountService;
            _vwSupplierPaymentDetailService = vwSupplierPaymentDetailService;
            _purchaseReturnQueryService = purchaseReturnQueryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _purchaseReturnQueryService.GetPurchaseReturnePreviewAsync(id);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Create(Guid purchaseInvoiceId)
        {
            try
            {
                var formDto = await _purchaseReturnService.PrepareInvoiceForReturnAsync(purchaseInvoiceId);
                return View(formDto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Edit(Guid purchaseReturnId)
        {
            try
            {
                var formDto = new PurchaseReturnFormDto();
                formDto.PurchaseReturn = await _purchaseReturnService.FindWithDetailsAsync(purchaseReturnId);
                formDto.OriginalInvoiceDetails = await _vwPurchaseInvoiceService.GetInvoiceDetailsAsync(formDto.PurchaseReturn.OriginalInvoiceId);
                return View(nameof(Create), formDto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([Bind(Prefix = "PurchaseReturn")]  PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                var formDto = await _purchaseReturnService.PrepareInvoiceForReturnAsync(dto.OriginalInvoiceId);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), formDto);
            }

            try
            {
                var result = await _purchaseReturnService.PurchaseReturnHandlerAsync(dto, attachments, submitAction);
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

            var formDtoOnError = await _purchaseReturnService.PrepareInvoiceForReturnAsync(dto.OriginalInvoiceId);

            return View(nameof(Create), formDtoOnError);
        }
    }
}
