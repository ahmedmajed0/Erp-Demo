using BL.Contracts.Services.Package;
using BL.Contracts.Services.Subscription;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Threading.Tasks;
using Ui.Controllers.Base;

namespace Ui.Controllers.Plan
{
    public class PlansController : BaseController
    {
        private readonly IPlanService _planService;
        private readonly ISubscriptionService _subscriptionService;
        public PlansController(
            IPlanService planService,
            ISubscriptionService subscriptionService,
            Serilog.ILogger logger) : base(logger)
        {
            _planService = planService;
            _subscriptionService = subscriptionService;
        }
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var items = await _planService.GetAllAsync();
                return View(items);
            }
            catch (Exception ex)
            {
                return HandleException(ex);
            }
        }


        //public IActionResult Details(Guid? id)
        //{
        //    try
        //    {
        //        var plan = _planService.FindById((Guid)id);

        //        if (id == null || plan.PlanType == PlanType.Free)
        //            return Redirect("~/Subscripe/FreeTrialSignUp");


        //        //var dto = id == null ? new CarDto() : _carService.FindById(id ?? Guid.Empty);
        //        return View(dto);
        //    }
        //    catch (Exception ex)
        //    {
        //        return RedirectToAction("Error", "Home");
        //    }
        //}
    }
}
