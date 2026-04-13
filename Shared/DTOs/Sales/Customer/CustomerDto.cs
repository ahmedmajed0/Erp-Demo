using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Sales.Customer
{
    public class CustomerDto : BaseDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [MinLength(1, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        [MaxLength(100, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsBusinessCustomer { get; set; }   // B2B vs B2C
        public string? BusinessName { get; set; }
        public string? VATNumber { get; set; }
        public string? WebsiteUrl { get; set; }
        public decimal OpeningBalance { get; set; } = 0;
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!; // CUS-0001
    }
}
