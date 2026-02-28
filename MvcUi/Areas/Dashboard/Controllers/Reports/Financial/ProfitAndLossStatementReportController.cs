using Microsoft.AspNetCore.Mvc;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Reports.Financial
{
    [Area("Dashboard")]
    public class ProfitAndLossStatementReportController : DashboardController
    {
        public ProfitAndLossStatementReportController(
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
