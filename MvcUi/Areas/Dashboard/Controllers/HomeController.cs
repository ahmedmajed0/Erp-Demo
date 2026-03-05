using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Package;
using Microsoft.AspNetCore.Mvc;
using Ui.Areas.Client.Controllers.Base;

namespace MvcUi.Areas.Client.Controllers
{
    [Area("Dashboard")]
    public class HomeController : DashboardController
    {
        private readonly IOrganizationService _organizationService;
        private readonly IPlanFieldsService _packageFieldService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger,
            IOrganizationService organizationService,
            IPlanFieldsService packageFieldService,
            Serilog.ILogger logger2) : base(logger2)
        {
            _organizationService = organizationService;
            _packageFieldService = packageFieldService;
            _logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            var organizationId = CurrentOrganizationId;
            var org = await _organizationService.FindByIdAsync(CurrentOrganizationId);
            return View(org);
        }

        public IActionResult Error()
        {
            return View();
        }
        
    }
}
