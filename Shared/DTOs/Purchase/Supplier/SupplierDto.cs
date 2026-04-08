using Common.Enumerations;
using Common.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Purchase.Supplier
{
    public class SupplierDto : BaseDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [MinLength(1, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        [MaxLength(100, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public string? WebsiteURL { get; set; }
        public string? VATNumber { get; set; }
        public decimal OpeningBalance { get; set; } = 0;
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!; // SUP-0001
        public ActivationStatus Status { get; set; }

        //  Formatted Properties 
        public string StatusText => Status.GetLocalizedName();
    }
}
