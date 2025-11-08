using Microsoft.AspNetCore.Mvc;

namespace Ui.Areas.Dashboard.Controllers.Inventory
{
    [Area("Dashboard")]
    public class InventoryTransactionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
