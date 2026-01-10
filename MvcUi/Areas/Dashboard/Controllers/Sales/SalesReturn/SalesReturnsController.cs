using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.Sales.SalesReturn;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Sales.SalesReturn;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Sales.SalesReturn
{
    [Area("Dashboard")]
    public class SalesReturnsController : DashboardController
    {
        private readonly ISalesReturnService _salesReturnService;
        private readonly ISalesReturnQueryService _salesReturnQueryService;
        public SalesReturnsController(
            ISalesReturnService salesReturnService,
            Serilog.ILogger logger,
            ISalesReturnQueryService salesReturnQueryService)
            : base(logger)
        {
            _salesReturnService = salesReturnService;
            _salesReturnQueryService = salesReturnQueryService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> View(Guid id)
        {
            try
            {
                var dto = await _salesReturnQueryService.GetSalesReturnePreviewAsync(id);

                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Create(Guid salesInvoiceId)
        {
            try
            {
                var formDto = await _salesReturnService.PrepareInvoiceForReturnAsync(salesInvoiceId);
                return View(formDto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> Edit(Guid salesReturnId)
        {
            try
            {
                var formDto = new SalesReturnFormDto();
                formDto.SalesReturn = await _salesReturnService.FindWithDetailsAsync(salesReturnId);
                formDto.OriginalInvoiceDetails = await _salesReturnQueryService.GetInvoiceDetailsAsync(formDto.SalesReturn.OriginalInvoiceId);
                return View(nameof(Create), formDto);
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
                var formDto = await _salesReturnService.PrepareInvoiceForReturnAsync(dto.OriginalInvoiceId);
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Create), formDto);
            }

            try
            {
                var result = await _salesReturnService.SalesReturnHandlerAsync(dto, attachments, submitAction);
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

            var formDtoOnError = await _salesReturnService.PrepareInvoiceForReturnAsync(dto.OriginalInvoiceId);

            return View(nameof(Create), formDtoOnError);
        }
    }
}
