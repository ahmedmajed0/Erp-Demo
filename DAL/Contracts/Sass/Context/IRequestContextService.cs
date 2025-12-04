using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contracts.Sass.Context
{
    public interface IRequestContextService
    {
        Guid UserId { get; }
        Guid OrganizationId { get; }
    }
}
