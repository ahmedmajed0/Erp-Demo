using Domains.Entities;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Identity
{
    public class TbClient : BaseEntity
    {

        //Relationships
        public string ApplicationUserId { get; set; } = null!;


        public virtual ApplicationUser? ApplicationUser { get; set; }
        public virtual ICollection<TbProduct> Products { get; set; } = new HashSet<TbProduct>();
        public virtual ICollection<TbOrganization> Organizations { get; set; } = new HashSet<TbOrganization>();
    }
}
