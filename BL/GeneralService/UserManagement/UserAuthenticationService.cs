using BL.Contracts.GeneralService;
using BL.Contracts.GeneralService.Notification;
using BL.Contracts.GeneralService.UserManagement;
using Domains.Enums;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Resources;
using Shared.DTOs.User;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BL.GeneralService.UserManagement
{
    public class UserAuthenticationService : IUserAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ISmsService _smsService;
        private readonly IVerificationCodeService _verificationCodeService;
        public UserAuthenticationService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ISmsService smsService,
            IVerificationCodeService verificationCodeService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _smsService = smsService;
            _verificationCodeService = verificationCodeService;
        }

        public async Task<OperationResult> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var response = new OperationResult();

                var user = await _userManager.FindByEmailAsync(loginDto.Email);

                // check first if user deleted or not
                if (user == null)
                    return new OperationResult { Success = false, Errors = new[] { "Not found user" } };

                if (user.UserState == UserStateType.Deleted || user == null)
                {
                    response.Success = false;
                    response.Message = UserResources.UserNotFound;
                    return response;
                }

                var result = await _signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, isPersistent: false, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    response.Success = true;
                    response.Message = "Login successfully.";
                    return response;
                }

                response.Success = false;
                response.Message = "Cannot login";
                return response;
            }
            catch (Exception ex)
            {

                return new OperationResult { Success = false, Message = "Failed to login user status." };
            }
        } // finished

        public async Task<ApplicationUser> GetAuthenticatedUserAsync(ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }


        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

    }
}
