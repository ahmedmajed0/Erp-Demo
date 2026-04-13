using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseReturn;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.ViewModels.Purchase.PurchaseReturn;

namespace Ui.Areas.Dashboard.Controllers.Purchase.PurchaseReturn
{
    [Area("Dashboard")]
    public class PurchaseReturnsController : DashboardController
    {
        private readonly IPurchaseReturnService _purchaseReturnService;
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        public PurchaseReturnsController(
            IPurchaseInvoiceService purchaseInvoiceService,
            IPurchaseReturnService purchaseReturnService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _purchaseInvoiceService = purchaseInvoiceService;
            _purchaseReturnService = purchaseReturnService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _purchaseReturnService.GetPreviewAsync(id);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Create(Guid? purchaseInvoiceId)
        {
            try
            {
                PurchaseReturnFormViewModel formDto;

                if (purchaseInvoiceId.HasValue)
                {
                    formDto = await BuildFormViewModelAsync(purchaseInvoiceId.Value);
                }
                else
                {
                    formDto = new PurchaseReturnFormViewModel
                    {
                        PurchaseReturn = new PurchaseReturnDto
                        {
                            Items = new List<PurchaseReturnItemDto>()
                        }
                    };
                }

                return View(formDto);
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
                var purchaseReturn = await _purchaseReturnService.FindWithDetailsByIdAsync(id);
                var viewModel = await BuildFormViewModelAsync(purchaseReturn.OriginalInvoiceId,purchaseReturn,currentReturnId: id);
                return View(nameof(Create), viewModel);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([Bind(Prefix = "PurchaseReturn")] PurchaseReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), await BuildFormViewModelAsync(
                    dto.OriginalInvoiceId,
                    dto,
                    currentReturnId: dto.Id == Guid.Empty ? null : dto.Id));
            }

            try
            {
                var result = await _purchaseReturnService.SaveAsync(dto, attachments, submitAction);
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

            return View(nameof(Create), await BuildFormViewModelAsync(
                dto.OriginalInvoiceId,
                dto,
                currentReturnId: dto.Id == Guid.Empty ? null : dto.Id));
        }


        // ── Helper ────────────────────────────────────────────────────────────────
        private async Task<PurchaseReturnFormViewModel> BuildFormViewModelAsync(
            Guid invoiceId,
            PurchaseReturnDto existingReturn = null,
            Guid? currentReturnId = null)
        {
            var invoiceDetails = await _purchaseInvoiceService.GetReturnableItemsPreviewAsync(invoiceId, currentReturnId);

            return new PurchaseReturnFormViewModel
            {
                OriginalInvoiceDetails = invoiceDetails,
                PurchaseReturn = existingReturn ?? new PurchaseReturnDto
                {
                    OriginalInvoiceId = invoiceDetails.Invoice.Id,
                    SupplierId = invoiceDetails.Invoice.SupplierId,
                    WarehouseId = invoiceDetails.Invoice.WarehouseId,
                    OrganizationId = invoiceDetails.Invoice.OrganizationId,
                    Items = new List<PurchaseReturnItemDto>()
                }
            };
        }
    }
}
