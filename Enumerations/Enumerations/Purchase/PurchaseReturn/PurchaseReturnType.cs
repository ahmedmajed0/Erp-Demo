using Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Purchase.PurchaseReturn
{
    public enum PurchaseReturnType
    {
        [Display(Name = "Damaged", ResourceType = typeof(ErpResources))]
        Defective = 1,

        [Display(Name = "Excess", ResourceType = typeof(ErpResources))]
        Overstocked = 2,

        [Display(Name = "WrongItem", ResourceType = typeof(ErpResources))]
        WrongItem = 3,

        [Display(Name = "PoorQuality", ResourceType = typeof(ErpResources))]
        PoorQuality = 4,

        [Display(Name = "Other", ResourceType = typeof(ErpResources))]
        Other = 5
    }
}
