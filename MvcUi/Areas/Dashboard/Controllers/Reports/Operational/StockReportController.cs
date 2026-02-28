using BL.Contracts.Services.Package;
using Microsoft.AspNetCore.Mvc;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Reports.Operational
{
    [Area("Dashboard")]
    public class StockReportController : DashboardController
    {
        public StockReportController(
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
