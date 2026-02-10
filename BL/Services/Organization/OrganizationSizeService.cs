using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Shared.DTOs.Organization;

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
