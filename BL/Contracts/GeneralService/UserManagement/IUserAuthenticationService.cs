using Domains.Identity;
using Shared.DTOs.User;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.UserManagement
{
    public interface IUserAuthenticationService
    {
        Task<ApplicationUser> GetAuthenticatedUserAsync(ClaimsPrincipal principal);
        Task<OperationResult> LoginAsync(LoginDto loginDto);


        Task SignOutAsync();
    }
}
