using Shared.DTOs.User.Client;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.GeneralService.UserManagement
{
    public interface ITenantRegistrationService
    {
        //Task<OperationResult> RegisterAdminAsync(AdminRegistrationDto userDto, Guid CreatorId);
        Task<OperationResultWithId> RegisterTenantAsync(ClientRegistrationDto clientDto);
        //Task<OperationResult> RegisterMarketerAsync(string recruitmentLinkCode, MarketerRegistrationDto userDto);
        //Task<OperationResult> IsValidLinkForMarketerRegistration(string recruitmentLinkCode);
    }
}
