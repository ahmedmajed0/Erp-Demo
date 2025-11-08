using BL.Contracts.Services.Base;
using Domains.Entities.Organization;
using Shared.DTOs.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Organization
{
    public interface IOrganizationSectorService : IBaseService<TbOrganizationSector, OrganizationSectorDto>
    {
    }
}
