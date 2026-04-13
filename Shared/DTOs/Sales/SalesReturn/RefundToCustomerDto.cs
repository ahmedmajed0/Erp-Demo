using Resources;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class RefundToCustomerDto
    {
        [Required]
        public Guid SalesReturnId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid AccountId { get; set; }

        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string? Description { get; set; }
    }
}
