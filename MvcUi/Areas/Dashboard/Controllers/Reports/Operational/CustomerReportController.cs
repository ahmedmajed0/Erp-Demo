using Microsoft.AspNetCore.Mvc;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Reports.Operational
{
    [Area("Dashboard")]
    public class CustomerReportController : DashboardController
    {
        public CustomerReportController(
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
