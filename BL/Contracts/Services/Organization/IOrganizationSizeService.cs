using BL.Contracts.Services.Base;
using Domains.Entities.Organization;
using Shared.DTOs.Organization;

namespace BL.Contracts.Services.Organization
{
    public interface IOrganizationSizeService : IBaseService<TbOrganizationSize, OrganizationSizeDto>
    {
    }
}
