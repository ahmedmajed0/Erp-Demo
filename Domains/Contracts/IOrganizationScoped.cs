using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Contracts
{
    public interface IOrganizationScoped
    {
        Guid OrganizationId { get; set; }
    }
}
