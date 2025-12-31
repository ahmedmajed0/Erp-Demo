using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Tax;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.PaymentTerm;
using Shared.DTOs.Tax;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.PaymentTerm
{
     [Area("Dashboard")]
    public class PaymentTermsController : DashboardController
    {
        private readonly IPaymentTermService _paymentTermService;
        public PaymentTermsController(
            IPaymentTermService paymentTermService,
            Serilog.ILogger logger)
            : base(logger)
        {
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
                PaymentTermDto dto = new PaymentTermDto();
                if (id == null)
                    return View(dto);

                dto = await _paymentTermService.FindByIdAsync(id ?? Guid.Empty);
                return View(dto);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }

        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _paymentTermService.DeleteAsync(id);
                if (result)
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.DeletedSuccessfully;
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.DeleteFailed;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PaymentTermDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _paymentTermService.SaveAsync(dto);
                if (result)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect("~/Dashboard/PaymentTerms/Index");
                }
                else
                    TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            return View(nameof(Details), dto);
        }
    }
}
