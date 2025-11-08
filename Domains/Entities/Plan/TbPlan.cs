using Common.Enumerations.Plan;
using Domains.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Package
{
    public class TbPlan : BaseEntity
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? ElectronicInvoicing { get; set; }
        public int MaxUsesrsCount { get; set; }
        public int MaxWarehousesCount { get; set; }
        public decimal MonthlyPrice { get; set; }
        public decimal YearlyPrice { get; set; }
        public PlanType PlanType { get; set; }

        //Relationships
        public virtual ICollection<TbSubscription> Subscriptions { get; set; } = new HashSet<TbSubscription>();
        public virtual ICollection<TbPlanField> PlanFields { get; set; } = new HashSet<TbPlanField>();
    }
}
