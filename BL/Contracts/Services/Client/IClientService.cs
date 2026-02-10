using BL.Contracts.Services.Base;
using Domains.Identity;
using Shared.DTOs.User.Client;

namespace BL.Contracts.Services.Client
{
    public interface IClientService : IBaseService<TbClient, ClientDto>
    {
        Task<ClientDto> FindByUserIdAsync(Guid userId);

    }
}
