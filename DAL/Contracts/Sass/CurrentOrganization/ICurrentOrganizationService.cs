using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contracts.Sass.CurrentOrganization
{
    public interface ICurrentOrganizationService
    {
        Guid GetCurrentOrganizationId();
    }
}
