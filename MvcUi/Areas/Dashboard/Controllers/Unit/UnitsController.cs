using BL.Contracts.Services.Unit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Unit;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Unit
{
    [Area("Dashboard")]
    [Authorize]
    public class UnitsController : DashboardController
    {
        public UnitsController(Serilog.ILogger logger): base(logger)
        {
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
