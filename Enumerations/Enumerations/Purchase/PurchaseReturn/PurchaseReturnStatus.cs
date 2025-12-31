using Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Purchase.PurchaseReturn
{
    public enum PurchaseReturnStatus
    {
        [Display(Name = "Draft", ResourceType = typeof(ErpResources))]
        Draft = 1,

        [Display(Name = "Approved", ResourceType = typeof(ErpResources))]
        Approved = 2,

        [Display(Name = "PartiallyUsed", ResourceType = typeof(ErpResources))]
        PartiallyUsed = 3,

        [Display(Name = "FullyUsed", ResourceType = typeof(ErpResources))]
        FullyUsed = 4,

        [Display(Name = "Cancelled", ResourceType = typeof(ErpResources))]
        Cancelled = 5
    }
}
