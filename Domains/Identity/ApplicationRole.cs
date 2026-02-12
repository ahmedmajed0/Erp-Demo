using Domains.Entities.Organization;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Identity
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public virtual ICollection<TbOrganizationRole> OrganizationRoles { get; set; } = new HashSet<TbOrganizationRole>();
        public virtual ICollection<TbOrganizationUserRole> OrganizationUserRoles { get; set; } = new HashSet<TbOrganizationUserRole>();
    }
}
