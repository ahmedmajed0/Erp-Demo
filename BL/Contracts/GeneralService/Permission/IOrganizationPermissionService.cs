using Shared.GeneralModels.CMS;
using Shared.GeneralModels.ResultModels;

namespace BL.Contracts.GeneralService.Permission
{
    public interface IOrganizationPermissionService
    {
        Task<PermissionFormDto> GetRoleWithPermissions(Guid roleId);
        Task<OperationResult> SaveRoleWithPermissions(PermissionFormDto dto);
        Task<bool> DeleteRoleAsync(Guid roleId);
    }
}
