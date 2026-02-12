using Common.Enumerations.User;
using Domains.Contracts;

namespace Domains.Views.Organization
{
    public class VwOrganizationUser : IOrganizationScoped
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public DateTime LastLoginDate { get; set; }
        public UserStateType UserState { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = null!;
    }
}
