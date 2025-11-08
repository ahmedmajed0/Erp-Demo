using BL.Contracts.Services.Package;
using BL.Services.Package;
using Microsoft.AspNetCore.Mvc;
using MvcUi.Models;
using Shared.DTOs.Package;
using System.Diagnostics;
using System.Threading.Tasks;
using Ui.Controllers.Base;

namespace MvcUi.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IPlanService _packageService;
        private readonly IPlanFieldsService _packageFieldService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger,
            IPlanService packageService,
            IPlanFieldsService packageFieldService,
            Serilog.ILogger logger2) : base(logger2)
        {
            _packageService = packageService;
            _packageFieldService = packageFieldService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var packages = await _packageService.GetAllAsync();
                return View(packages);
            }
            catch (Exception ex)
            {
                return Redirect("~/Home/Error");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
