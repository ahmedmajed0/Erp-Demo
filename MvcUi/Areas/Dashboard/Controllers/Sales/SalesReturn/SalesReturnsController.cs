using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesReturn;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Sales.SalesReturn;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.ViewModels.Sales.SalesReturn;

namespace Ui.Areas.Dashboard.Controllers.Sales.SalesReturn
{
    [Area("Dashboard")]
    public class SalesReturnsController : DashboardController
    {
        private readonly ISalesReturnService _salesReturnService;
        private readonly ISalesInvoiceService _salesInvoiceService;
        public SalesReturnsController(
            Serilog.ILogger logger,
            ISalesReturnService salesReturnService,
            ISalesInvoiceService salesInvoiceService)
            : base(logger)
        {
            _salesReturnService = salesReturnService;
            _salesInvoiceService = salesInvoiceService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _salesReturnService.GetPreviewAsync(id);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Create(Guid? salesInvoiceId)
        {
            try
            {
                SalesReturnFormViewModel formDto;

                if (salesInvoiceId.HasValue)
                {
                    formDto = await BuildFormViewModelAsync(salesInvoiceId.Value);
                }
                else
                {
                    formDto = new SalesReturnFormViewModel
                    {
                        SalesReturn = new SalesReturnDto
                        {
                            Items = new List<SalesReturnItemDto>()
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
                var salesReturn = await _salesReturnService.FindWithDetailsByIdAsync(id);
                var viewModel = await BuildFormViewModelAsync(salesReturn.OriginalInvoiceId, salesReturn, currentReturnId: id);
                return View(nameof(Create), viewModel);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([Bind(Prefix = "SalesReturn")] SalesReturnDto dto, List<IFormFile> attachments, SaveActionType submitAction)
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
                var result = await _salesReturnService.SaveAsync(dto, attachments, submitAction);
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
        private async Task<SalesReturnFormViewModel> BuildFormViewModelAsync(
            Guid invoiceId,
            SalesReturnDto existingReturn = null,
            Guid? currentReturnId = null)
        {
            var invoiceDetails = await _salesInvoiceService.GetReturnableItemsPreviewAsync(invoiceId, currentReturnId);

            return new SalesReturnFormViewModel
            {
                OriginalInvoiceDetails = invoiceDetails,
                SalesReturn = existingReturn ?? new SalesReturnDto
                {
                    OriginalInvoiceId = invoiceDetails.Invoice.Id,
                    CustomerId = invoiceDetails.Invoice.CustomerId,
                    WarehouseId = invoiceDetails.Invoice.WarehouseId,
                    OrganizationId = invoiceDetails.Invoice.OrganizationId,
                    Items = new List<SalesReturnItemDto>()
                }
            };
        }
    }
}
