using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.GeneralService.UserManagement
{
    public interface IAuthRedirectService
    {
        Task<string> GetRedirectUrlAsync(Guid userId);
    }
}
