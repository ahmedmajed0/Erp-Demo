using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Domains.Entities.Package;
using Shared.DTOs.Organization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services.Organization
{
    public class OrganizationSizeService : BaseService<TbOrganizationSize, OrganizationSizeDto>, IOrganizationSizeService
    {
        private readonly ITableRepository<TbOrganizationSize> _baseRepository;
        private readonly IBaseMapper _mapper;

        public OrganizationSizeService(ITableRepository<TbOrganizationSize> baseRepository, IBaseMapper mapper)
            : base(baseRepository, mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }
    }
}
