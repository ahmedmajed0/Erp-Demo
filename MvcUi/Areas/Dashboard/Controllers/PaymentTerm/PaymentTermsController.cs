using BL.Contracts.Services.PaymentTerm;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.PaymentTerm;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.PaymentTerm
{
    [Area("Dashboard")]
    public class PaymentTermsController : DashboardController
    {
        public PaymentTermsController(Serilog.ILogger logger): base(logger)
        {
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
