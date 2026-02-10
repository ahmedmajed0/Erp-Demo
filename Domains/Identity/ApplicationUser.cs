using Domains.Entities.Organization;
using Domains.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneCode { get; set; } = null!;

        public Guid CreatedBy { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public Guid? UpdatedBy { get; set; }    
        public DateTime? UpdatedDateUtc { get; set; }
        public DateTime LastLoginDate { get; set; }
        public UserStateType UserState { get; set; }

        public virtual ICollection<TbClient> Clients { get; set; } = new HashSet<TbClient>();
        public virtual ICollection<TbOrganizationUser> OrganizationUsers { get; set; } = new HashSet<TbOrganizationUser>();
    }
}
