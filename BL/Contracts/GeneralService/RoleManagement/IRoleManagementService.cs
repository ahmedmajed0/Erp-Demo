using Domains.Identity;
using Shared.GeneralModels.CMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.RoleManagement
{
    public interface IRoleManagementService
    {
        Task<IList<ApplicationUser>> GetUsersInRoleAsync(string role);
        Task<IEnumerable<RoleDto>> GetRolesAsync();
        Task<RoleDto> GetRoleByIdAsync(Guid roleId);
        Task<bool> DeleteUserAsync(Guid id);
    }
}
