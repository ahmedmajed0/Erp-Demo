using BL.Contracts.Services.Base;
using Domains.Entities.Organization;
using Microsoft.AspNetCore.Http;
using Shared.DTOs.Organization;
using Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Organization
{
    public interface IOrganizationService : IBaseService<TbOrganization, OrganizationDto>
    {
        Task<IEnumerable<OrganizationDto>> GetAllAsync(Guid userId);
        Task<List<Guid>> GetUserOrganizationIdsAsync(Guid userId);
        Task<OperationResult> SaveAsync(OrganizationDto dto, IFormFile file, Guid userId);
        Task<bool> ClientHasAccessAsync(Guid organizationId, Guid userId);
    }
}
