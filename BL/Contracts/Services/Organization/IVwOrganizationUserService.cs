using Shared.DTOs.Organization;
using Shared.DTOs.User.SearchDto;
using Shared.GeneralModels.PaginationModels;

namespace BL.Contracts.Services.Organization
{
    public interface IVwOrganizationUserService
    {
        Task<PaginatedDataModel<VwOrganizationUserDto>> GetPageAsync(UserSearchDto searchModel);
    }
}
