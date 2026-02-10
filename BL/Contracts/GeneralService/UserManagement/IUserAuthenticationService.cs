using Domains.Identity;
using Shared.DTOs.User;
using Shared.GeneralModels.ResultModels;
using System.Security.Claims;

namespace BL.Contracts.GeneralService.UserManagement
{
    public interface IUserAuthenticationService
    {
        Task<ApplicationUser> GetAuthenticatedUserAsync(ClaimsPrincipal principal);
        Task<OperationResult> LoginAsync(LoginDto loginDto);


        Task SignOutAsync();
    }
}
