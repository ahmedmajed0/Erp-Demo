using BL.Contracts.IMapper;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Organization;
using BL.Services.Base;
using BL.Services.Organization;
using DAL.Contracts.Repositories;
using Domains.Entities.Organization;
using Domains.Identity;
using Shared.DTOs.Organization;
using Shared.DTOs.User.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            var clientEntity =(await _baseRepository.GetAsync(a => a.ApplicationUserId == userId.ToString())).FirstOrDefault();
            var clientDto = _mapper.MapModel<TbClient, ClientDto>(clientEntity);
            return clientDto;
        }
    }
}
