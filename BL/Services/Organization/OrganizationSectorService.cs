using BL.Contracts.IMapper;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Shared.DTOs.Organization;

namespace BL.Services.Organization
{
    public class OrganizationSectorService : BaseService<TbOrganizationSector, OrganizationSectorDto>, IOrganizationSectorService
    {
        private readonly ITableRepository<TbOrganizationSector> _baseRepository;
        private readonly IBaseMapper _mapper;

        public OrganizationSectorService(ITableRepository<TbOrganizationSector> baseRepository, IBaseMapper mapper)
            : base(baseRepository, mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }
    }
}
