using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.IMapper;
using Common.Enumerations.Identity;
using DAL.Contracts.UnitOfWork;
using Domains.Enums;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Resources;
using Shared.DTOs.User.Client;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.GeneralService.UserManagement
{
    public class UserRegistrationService : IUserRegistrationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _marketerUnitOfWork;
        private readonly IBaseMapper _mapper;

        public UserRegistrationService(UserManager<ApplicationUser> userManager,
            IUnitOfWork marketerUnitOfWork,
            IBaseMapper mapper)
        {
            _userManager = userManager;
            _marketerUnitOfWork = marketerUnitOfWork;
            _mapper = mapper;
        }



        public async Task<OperationResultWithId> RegisterClientAsync(ClientRegistrationDto userDto)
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
            applicationUser.Id = Guid.NewGuid().ToString();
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
                    var addedToRole = (await _userManager.AddToRoleAsync(applicationUser, RoleType.Client)).Succeeded;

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

        //private async Task<string> GetNextPathCode(string SponsorPathCode)
        //{
        //    if (!_marketerUnitOfWork.TableRepository<TbMarketer>().IsExists("PathCode", SponsorPathCode))
        //        throw new Exception("Can't find sponsor");

        //    var hasLeft = _marketerRepository.IsExists("PathCode", SponsorPathCode + "1");
        //    var hasRight = _marketerRepository.IsExists("PathCode", SponsorPathCode + "2");

        //    if (hasLeft == false && hasRight == false)
        //        return SponsorPathCode + "1";
        //    else if (hasLeft == true && hasRight == false)
        //        return SponsorPathCode + "2";
        //    else
        //        return null;
        //}


        //private async Task<string> SaveImage(string image)
        //{
        //    // Check if the file is null or empty
        //    if (image == null || image.Length == 0)
        //    {
        //        throw new ValidationException(ValidationResources.ImageRequired);
        //    }

        //    // Validate the file
        //    var imageValidation = _fileUploadService.ValidateFile(image);
        //    if (!imageValidation.isValid)
        //    {
        //        throw new ValidationException(imageValidation.errorMessage);
        //    }

        //    try
        //    {
        //        // Convert the file to byte array
        //        var imageBytes = await _fileUploadService.GetFileBytesAsync(image);

        //        // Resize the image
        //        var resizedImage = _imageProcessingService.ResizeImage(imageBytes, 1024, 1024);

        //        // Convert the resized image to WebP format
        //        var webpImage = _imageProcessingService.ConvertToWebP(resizedImage);

        //        // Upload the WebP image to the specified location
        //        var imagePath = await _fileUploadService.UploadFileAsync(webpImage, "Images/IdAndPassports");

        //        // Return the path of the uploaded image
        //        return imagePath;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ApplicationException(ValidationResources.ErrorProcessingImage, ex);
        //    }
        //}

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
