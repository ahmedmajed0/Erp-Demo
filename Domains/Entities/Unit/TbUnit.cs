using Domains.Contracts;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Unit
{
    public class TbUnit : BaseEntity, IOrganizationScoped
    {
        public string TitleAr { get; set; } = null!;
        public string TitleEn { get; set; } = null!;
        public Guid OrganizationId { get; set; }

        // Relationships
        public virtual TbOrganization? Orgainzation { get; set; }
        public virtual ICollection<TbProduct> Products { get; set; } = new HashSet<TbProduct>();
    }
}
