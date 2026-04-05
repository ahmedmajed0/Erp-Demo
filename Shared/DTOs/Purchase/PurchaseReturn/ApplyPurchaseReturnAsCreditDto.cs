using Resources;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class ApplyPurchaseReturnAsCreditDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid PurchaseReturnId { get; set; }

        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal CreditAmount { get; set; }

    }
}
