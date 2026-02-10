using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Organization
{
    public class VwOrganizationRole : IOrganizationScoped
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        public bool IsDeleted { get; set; }
        public int UsersCount { get; set; }
        public DateTime CreatedDateUtc { get; set; }
    }
}
