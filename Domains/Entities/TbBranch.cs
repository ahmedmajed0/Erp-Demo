using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class TbBranch : BaseEntity, IOrganizationScoped
    {
        public string Name { get; set; } = null!;
        public string? City { get; set; }
        public string? BuildingNumber { get; set; }
        public string? StreetName { get; set; }
        public string? PostalCode { get; set; }

        //Relationships
        public Guid OrganizationId { get; set; }
        public Guid CountryId { get; set; }
        public virtual TbOrganization? Organization { get; set; }
        public virtual TbCountry? Country { get; set; }
    }
}
