using Domains.Entities.Base;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Organization
{
    public class TbOrganizationSector : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        public virtual ICollection<TbOrganization> Organizations { get; set; } = new HashSet<TbOrganization>();
    }
}
