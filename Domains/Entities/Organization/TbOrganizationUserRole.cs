using Domains.Entities.Base;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Organization
{
    public class TbOrganizationUserRole : BaseEntity
    {
        public Guid OrganizationUserId { get; set; }
        public Guid OrganizationRoleId { get; set; }

        public virtual TbOrganizationUser? OrganizationUser { get; set; }
        public virtual TbOrganizationRole? OrganizationRole { get; set; }
    }
}
