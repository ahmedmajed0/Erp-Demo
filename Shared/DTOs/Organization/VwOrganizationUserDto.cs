using Common.Enumerations.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Organization
{
    public class VwOrganizationUserDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; } 
        public DateTime LastLoginDate { get; set; }
        public UserStateType UserState { get; set; }
        public string RoleName { get; set; } = null!;
    }
}
