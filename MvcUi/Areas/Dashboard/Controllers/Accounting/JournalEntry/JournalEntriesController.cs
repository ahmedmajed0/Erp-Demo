using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Accounting.JournalEntry;
using Common.Enumerations.Purchase.PurchaseOrder;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Accounting.JournalEntry;
using Shared.DTOs.Sales.SalesInvoice;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Accounting.JournalEntry
{
    [Area("Dashboard")]
    public class JournalEntriesController : DashboardController
    {
        private readonly IJournalEntryService _journalEntryService;
        private readonly IChartOfAccountService _chartOfAccountService;
        public JournalEntriesController(
            IJournalEntryService journalEntryService,
            IChartOfAccountService chartOfAccountService,
            Serilog.ILogger logger)
            : base(logger)
        {
            _journalEntryService = journalEntryService;
            _chartOfAccountService = chartOfAccountService;
        }

        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> Create()
        {
            var dto = new JournalEntryFromDto();
            dto.Accounts = await _chartOfAccountService.GetAllAsync();

            return View(dto);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var dto = new JournalEntryFromDto();

                dto.Accounts = await _chartOfAccountService.GetAllAsync();
                dto.JournalEntry = await _journalEntryService.FindWithDetailsAsync(id);

                return View(nameof(Create), dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(JournalEntryFromDto dto, List<IFormFile> attachments, SaveActionType submitAction)
        {
            if (!ModelState.IsValid)
            {
                dto.Accounts = await _chartOfAccountService.GetAllAsync();
                TempData["ErrorMessage"] = ValidationResources.ValidationError;

                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _journalEntryService.JournalEntryHandlerAsync(dto.JournalEntry, attachments, submitAction);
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
            dto.Accounts = await _chartOfAccountService.GetAllAsync();

            return View(nameof(Create), dto);
        }
    }
}
