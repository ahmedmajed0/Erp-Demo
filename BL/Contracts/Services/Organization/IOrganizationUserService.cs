using Shared.DTOs.Organization;
using Shared.DTOs.User.Client;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Organization
{
    public interface IOrganizationUserService
    {
        Task<OperationResult> CreateAsync(OrganizationUserDto userDto);
        Task<OperationResult> SaveAsync(OrganizationUserDto userDto);
        Task<OrganizationUserDto> FindByIdAsync(Guid id);
        Task<OperationResult> DeleteAsync(Guid id);
    }
}
