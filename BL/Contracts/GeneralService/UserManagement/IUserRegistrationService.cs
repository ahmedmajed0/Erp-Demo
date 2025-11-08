using Shared.DTOs.User.Client;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.UserManagement
{
    public interface IUserRegistrationService
    {
        //Task<OperationResult> RegisterAdminAsync(AdminRegistrationDto userDto, Guid CreatorId);
        Task<OperationResultWithId> RegisterClientAsync(ClientRegistrationDto clientDto);
        //Task<OperationResult> RegisterMarketerAsync(string recruitmentLinkCode, MarketerRegistrationDto userDto);
        //Task<OperationResult> IsValidLinkForMarketerRegistration(string recruitmentLinkCode);
    }
}
