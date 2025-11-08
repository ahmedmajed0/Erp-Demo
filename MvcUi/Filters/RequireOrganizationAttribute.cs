using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Ui.Filters
{
    public class RequireOrganizationAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var currentOrgId = context.HttpContext.Session.GetString("CurrentOrganizationId");

            if (string.IsNullOrEmpty(currentOrgId))
            {

                // Redirect to organizations list
                context.Result = new RedirectToActionResult("Index", "Organizations", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
