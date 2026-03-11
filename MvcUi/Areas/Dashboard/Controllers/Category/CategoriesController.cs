using BL.Contracts.Services.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Category;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.Category
{
    [Area("Dashboard")]
    [Authorize]
    public class CategoriesController : DashboardController
    {
        public CategoriesController(Serilog.ILogger logger): base(logger)
        {
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
