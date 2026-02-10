using BL.Contracts.GeneralService.Permission;
using BL.Contracts.IMapper;
using Common.Enumerations.Permissions;
using DAL.Contracts.UnitOfWork;
using Domains.Entities.Organization;
using Domains.Identity;
using Microsoft.AspNetCore.Identity;
using Resources;
using Shared.GeneralModels.CMS;
using Shared.GeneralModels.Permissions;
using Shared.GeneralModels.ResultModels;
using System.Security.Claims;

namespace BL.GeneralService.Permission
{
    public class OrganizationPermissionService : IOrganizationPermissionService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IBaseMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public OrganizationPermissionService(
            RoleManager<ApplicationRole> roleManager, IBaseMapper mapper, IUnitOfWork unitOfWork)
        {
            _roleManager = roleManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<PermissionFormDto> GetRoleWithPermissions(Guid roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());
            if (role == null) throw new ArgumentException(UserResources.RoleNotFound, nameof(roleId));

            var roleClaims = (await _roleManager.GetClaimsAsync(role)).Select(c => c.Value).ToList();
            var allPermissions = OrganizationPermissions.GenerateAllPermissions().Select(p => new CheckBoxDto { DisplayValue = p }).ToList();

            foreach (var permission in allPermissions)
            {
                if (roleClaims.Any(c => c == permission.DisplayValue))
                    permission.IsSelected = true;
            }

            var dto = new PermissionFormDto
            {
                RoleId = roleId,
                RoleName = role.Name,
                RoleClaims = allPermissions
            };

            return dto;
        }

        public async Task<OperationResult> SaveRoleWithPermissions(PermissionFormDto dto)
        {
            if (dto.RoleId == Guid.Empty)
                return await CreateRoleWithPermissionsAsync(dto);

            return await UpdateRoleWithPermissionsAsync(dto);
        }

        public async Task<bool> DeleteRoleAsync(Guid roleId)
        {
            if (roleId == Guid.Empty)
                return false;

            var orgRole = (await _unitOfWork.TableRepository<TbOrganizationRole>()
                .GetAsync(x => x.RoleId == roleId))
                .FirstOrDefault();

            if (orgRole == null)
                return false;

            var hasUsers = (await _unitOfWork.TableRepository<TbOrganizationUserRole>()
                .GetAsync(x => x.OrganizationRoleId == orgRole.Id))
                .Any();

            if (hasUsers)
                return false;

            return await _unitOfWork.TableRepository<TbOrganizationRole>().DeleteAsync(orgRole.Id);
        }

        private async Task<OperationResult> CreateRoleWithPermissionsAsync(PermissionFormDto dto)
        {
            var role = new ApplicationRole
            {
                Name = dto.RoleName
            };

            var createResult = await _roleManager.CreateAsync(role);
            if (!createResult.Succeeded)
            {
                return OperationResult.FailureResult(createResult.Errors.Select(e => e.Description));
            }

            dto.RoleId = role.Id;

            foreach (var claim in (dto.RoleClaims ?? new List<CheckBoxDto>()).Where(c => c.IsSelected))
            {
                await _roleManager.AddClaimAsync(role, new Claim(PermissionKeyWord.Permission, claim.DisplayValue));
            }

            var organizationRole = new TbOrganizationRole
            {
                RoleId = role.Id,
            };

            await _unitOfWork.TableRepository<TbOrganizationRole>().CreateAsync(organizationRole);

            return new OperationResult { Success = true, Message = NotifiAndAlertsResources.SavedSuccessfully };
        }

        private async Task<OperationResult> UpdateRoleWithPermissionsAsync(PermissionFormDto dto)
        {
            var role = await _roleManager.FindByIdAsync(dto.RoleId.ToString());
            if (role == null) throw new ArgumentException(UserResources.RoleNotFound, nameof(dto.RoleId));

            if (!string.IsNullOrWhiteSpace(dto.RoleName) && !string.Equals(role.Name, dto.RoleName, StringComparison.Ordinal))
            {
                role.Name = dto.RoleName;
                await _roleManager.UpdateAsync(role);
            }

            var desired = (dto.RoleClaims ?? new List<CheckBoxDto>()).ToList();
            var desiredSelected = desired.Where(c => c.IsSelected).Select(c => c.DisplayValue).ToHashSet();

            var existingClaims = await _roleManager.GetClaimsAsync(role);
            var existingPermissionValues = existingClaims.Select(c => c.Value).ToHashSet();

            foreach (var existing in existingClaims)
            {
                if (!desiredSelected.Contains(existing.Value))
                    await _roleManager.RemoveClaimAsync(role, existing);
            }

            foreach (var permission in desiredSelected)
            {
                if (!existingPermissionValues.Contains(permission))
                    await _roleManager.AddClaimAsync(role, new Claim(PermissionKeyWord.Permission, permission));
            }

            return new OperationResult { Success = true, Message = NotifiAndAlertsResources.SavedSuccessfully };
        }

    }
}
