using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Services.Base;
using DAL.Contracts.Repositories;
using Domains.Identity;
using Shared.DTOs.User.Client;

namespace BL.Services.Client
{

    public class ClientService : BaseService<TbClient, ClientDto>, IClientService
    {
        private readonly ITableRepository<TbClient> _baseRepository;
        private readonly IBaseMapper _mapper;

        public ClientService(
            ITableRepository<TbClient> baseRepository,
            IBaseMapper mapper)
            : base(baseRepository, mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }

        public async Task<ClientDto> FindByUserIdAsync(Guid userId)
        {
            var clientEntity = (await _baseRepository.GetAsync(a => a.ApplicationUserId == userId)).FirstOrDefault();
            var clientDto = _mapper.MapModel<TbClient, ClientDto>(clientEntity);
            return clientDto;
        }
    }
}
