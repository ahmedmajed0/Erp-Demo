using Microsoft.AspNetCore.Mvc;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Reports.Financial
{
    [Area("Dashboard")]
    public class BalanceSheetController : DashboardController
    {
        public BalanceSheetController(
        Serilog.ILogger logger)
        : base(logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
