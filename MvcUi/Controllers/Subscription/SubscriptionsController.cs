using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Package;
using BL.Contracts.Services.Subscription;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Organization;
using Shared.DTOs.Subscription;
using Ui.Controllers.Base;

namespace Ui.Controllers.Subscription
{
    public class SubscriptionsController : BaseController
    {
        private readonly IPlanService _planService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IOrganizationSizeService _organizationSizeService;
        private readonly IOrganizationSectorService _organizationSectorService;
        public SubscriptionsController(
            IPlanService planService,
            ISubscriptionService subscriptionService,
            IOrganizationSizeService organizationSizeService,
            IOrganizationSectorService organizationSectorService,
            Serilog.ILogger logger) : base(logger)
        {
            _planService = planService;
            _subscriptionService = subscriptionService;
            _organizationSizeService = organizationSizeService;
            _organizationSectorService = organizationSectorService;
        }

        public async Task<IActionResult> Details(Guid planId)
        {
            var plan = await _planService.FindByIdAsync(planId);

            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> FreeTrial()
        {
            FreePlanSubscripeDto dto = new FreePlanSubscripeDto();
            dto.Plan = await _planService.GettFreePlanAsync();
            await FillDetailsViewBag();
            return View(dto);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubscribeFreePlan(FreePlanSubscripeDto dto)
        {
            if (!ModelState.IsValid)
            {
                await FillDetailsViewBag();
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            try
            {
                var result = await _subscriptionService.StartFreeTrailAsync(dto);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = ErpResources.SuccessfullFreeSubscription;
                    return RedirectToAction("~/Login");
                }
            }
            catch (Exception ex)
            {
                await FillDetailsViewBag();
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }
            return View(nameof(FreeTrial), dto);
        }


        private async Task FillDetailsViewBag()
        {
            var organizationSizes = await _organizationSizeService.GetAllAsync() ?? new List<OrganizationSizeDto>();
            var organizationSectors = await _organizationSectorService.GetAllAsync() ?? new List<OrganizationSectorDto>();

            ViewBag.OrganizationSizes = organizationSizes;
            ViewBag.OrganizationSectors = organizationSectors;
        }
    }
}
