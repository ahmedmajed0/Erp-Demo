using Common.Enumerations.ReferenceCodeCounter;
using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;

namespace Domains.Entities.ReferenceCodeSequence
{
    public class TbReferenceCodeSequence : BaseEntity , IOrganizationScoped
    {
        public Guid OrganizationId { get; set; }
        public ReferenceCodeType Type { get; set; } 
        public string Prefix { get; set; } = null!;
        public int Year { get; set; }
        public int LastNumber { get; set; }

        public virtual TbOrganization? Organization { get; set; }
    }
}
