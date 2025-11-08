using Domains.Entities.Base;
using Domains.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities
{
    public class TbCountry : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        public virtual ICollection<TbBranch> Branches { get; set; } = new HashSet<TbBranch>();
    }
}
