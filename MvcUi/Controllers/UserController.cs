using BL.Contracts.Services.Package;
using BL.Contracts.Services.Subscription;
using Microsoft.AspNetCore.Mvc;
using Ui.Controllers.Base;

namespace Ui.Controllers
{
    public class UserController : BaseController
    {

        private readonly IPlanService _planService;
        private readonly ISubscriptionService _subscriptionService;
        public UserController(
            IPlanService planService,
            ISubscriptionService subscriptionService,
            Serilog.ILogger logger) : base(logger)
        {
            _planService = planService;
            _subscriptionService = subscriptionService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
