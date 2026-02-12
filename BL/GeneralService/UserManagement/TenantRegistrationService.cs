using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.IMapper;
using Common.Enumerations.Identity;
using Common.Enumerations.User;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Resources;
using Shared.DTOs.User.Client;
using Shared.GeneralModels.ResultModels;

namespace BL.GeneralService.UserManagement
{
    public class TenantRegistrationService : ITenantRegistrationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseMapper _mapper;

        public TenantRegistrationService(UserManager<ApplicationUser> userManager,
            IBaseMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }



        public async Task<OperationResultWithId> RegisterTenantAsync(ClientRegistrationDto userDto)
        {
            // Check if the mobile number is already registered
            var existingUser = await _userManager.Users.SingleOrDefaultAsync(u => u.Email == userDto.Email);
            if (existingUser != null)
            {
                return new OperationResultWithId
                {
                    Success = false,
                    Message = string.Format(UserResources.Email_Duplicate, userDto.Email),
                    Errors = new List<string> { string.Format(UserResources.Email_Duplicate, userDto.Email) }
                };
            }

            existingUser = await _userManager.Users.SingleOrDefaultAsync(u => u.UserName == userDto.Email);
            if (existingUser != null)
            {
                return new OperationResultWithId
                {
                    Success = false,
                    Message = string.Format(UserResources.UserName_Duplicate, userDto.Email),
                    Errors = new List<string> { string.Format(UserResources.UserName_Duplicate, userDto.Email) }
                };
            }

            // Map user DTO to ApplicationUser
            var applicationUser = _mapper.MapModel<ClientRegistrationDto, ApplicationUser>(userDto);
            applicationUser.Id = Guid.NewGuid();
            applicationUser.CreatedBy = Guid.Empty;
            applicationUser.CreatedDateUtc = DateTime.UtcNow;
            applicationUser.UserState = UserStateType.Active;

            try
            {
                var result = await _userManager.CreateAsync(applicationUser, userDto.Password);
                // Create the user

                if (result.Succeeded)
                {
                    // Add user to the specified role
                    var addedToRole = (await _userManager.AddToRoleAsync(applicationUser, RoleType.Tenant)).Succeeded;

                    if (!addedToRole)
                    {
                        throw new InvalidOperationException("Failed to add user to the specified role.");
                    }

                    return new OperationResultWithId
                    {
                        Success = true,
                        Message = NotifiAndAlertsResources.RegistrationSuccessful,
                        UserId = applicationUser.Id

                    };
                }

                // Map identity errors to user-friendly messages
                var friendlyErrors = result.Errors
                    .Select(e => GetUserFriendlyErrorMessage(e.Code))
                    .ToList();

                return new OperationResultWithId
                {
                    Success = false,
                    Message = NotifiAndAlertsResources.RegistrationFailed,
                    Errors = friendlyErrors
                };
            }
            catch (Exception ex)
            {
                return new OperationResultWithId()
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }


        #region Helper functions



        private string GetUserFriendlyErrorMessage(string errorCode)
        {
            return errorCode switch
            {
                "DuplicateEmail" => UserResources.Email_Duplicate,
                "DuplicateUserName" => UserResources.UserName_Duplicate,
                "InvalidEmail" => UserResources.Invalid_Email,
                "UserNameAlreadyTaken" => UserResources.UserName_Duplicate,
                "PasswordTooShort" => UserResources.Password_Too_Short,
                _ => NotifiAndAlertsResources.SaveFailed
            };
        }
        #endregion
    }
}
