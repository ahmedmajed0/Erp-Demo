using Common.Enumerations.User;
using Domains.Entities.Organization;
using Microsoft.AspNetCore.Identity;

namespace Domains.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public Guid CreatedBy { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public Guid? UpdatedBy { get; set; }    
        public DateTime? UpdatedDateUtc { get; set; }
        public DateTime LastLoginDate { get; set; }
        public UserStateType UserState { get; set; }

        public virtual ICollection<TbClient> Clients { get; set; } = new HashSet<TbClient>();
        public virtual ICollection<TbOrganizationUser> OrganizationUsers { get; set; } = new HashSet<TbOrganizationUser>();
        public virtual ICollection<TbOrganizationUserRole> OrganizationUserRoles { get; set; } = new HashSet<TbOrganizationUserRole>();
    }
}
