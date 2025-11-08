using Domains.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Package
{
    public class TbPlanField : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        //Relationships
        public Guid PackageId { get; set; } 
        public virtual TbPlan? Package { get; set; }
    }
}
