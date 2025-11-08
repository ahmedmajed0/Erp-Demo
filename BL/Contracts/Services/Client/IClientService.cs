using BL.Contracts.Services.Base;
using Domains.Identity;
using Shared.DTOs.User.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Client
{
    public interface IClientService : IBaseService<TbClient, ClientDto>
    {
        Task<ClientDto> FindByUserIdAsync(Guid userId);

    }
}
