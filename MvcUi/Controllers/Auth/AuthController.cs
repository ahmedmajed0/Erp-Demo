using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.Services.Subscription;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.User;
using Ui.Controllers.Base;

namespace Ui.Controllers.Auth
{
    [AllowAnonymous]
    public class AuthController : BaseController
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IAuthRedirectService _authRedirectService;
        private readonly IUserAuthenticationService _userAuthenticationService;
        public AuthController(
            ISubscriptionService subscriptionService,
            IAuthRedirectService authRedirectService,
            IUserAuthenticationService userAuthenticationService,
            Serilog.ILogger logger) : base(logger)
        {
            _subscriptionService = subscriptionService;
            _authRedirectService = authRedirectService;
            _userAuthenticationService = userAuthenticationService;
        }

        public IActionResult Login()
        {
            return View(new LoginDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                return RedirectToAction(nameof(Login), dto);
            }
            try
            {
                var result = await _userAuthenticationService.LoginAsync(dto);
                if (!result.Success)
                {

                    TempData["ErrorMessage"] = NotifiAndAlertsResources.LoginFailed;
                    return RedirectToAction(nameof(Login));
                }

                var redirectUrl = await _authRedirectService.GetRedirectUrlAsync(GuidUserId);
                // Clear any old session data
                HttpContext.Session.Clear();
                return LocalRedirect(redirectUrl);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.LoginFailed;
            }
            return RedirectToAction(nameof(Login));
        }

        public async Task<IActionResult> Logout()
        {
            // Clear session and auth
            HttpContext.Session.Clear(); // Destroy all session keys
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}
