using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Organization
{
    public class TbOrganizationUser : BaseEntity, IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public Guid UserId { get; set; }

        public virtual TbOrganization? Organization { get; set; }
        public virtual ApplicationUser? ApplicationUser { get; set; }
        public virtual ICollection<TbOrganizationUserRole> OrganizationUserRoles { get; set; } = new HashSet<TbOrganizationUserRole>();
    }
}
