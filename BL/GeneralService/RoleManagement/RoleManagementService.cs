using BL.Contracts.GeneralService.RoleManagement;
using Common.Enumerations.User;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.GeneralModels.CMS;

namespace BL.GeneralService.RoleManagement
{
    public class RoleManagementService : IRoleManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public RoleManagementService(UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IList<ApplicationUser>> GetUsersInRoleAsync(string role)
        {
            return (await _userManager.GetUsersInRoleAsync(role)).Where(u => u.UserState == UserStateType.Active).ToList();
        }

        public async Task<IEnumerable<RoleDto>> GetRolesAsync()
        {
            var roles = _roleManager.Roles.Select(a => new RoleDto { Id = a.Id, Name = a.Name }).ToList();
            return roles;
        }

        public async Task<RoleDto> GetRoleByIdAsync(Guid roleId)
        {
            var role = _roleManager.Roles.Where(a => a.Id == roleId).Select(a => new RoleDto { Id = a.Id, Name = a.Name }).FirstOrDefault();
            return role;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var applicationUser = await _userManager.FindByIdAsync(id.ToString());
            var roles = await _roleManager.Roles.ToListAsync();
            return (await _userManager.DeleteAsync(applicationUser)).Succeeded;
        }

    }
}

