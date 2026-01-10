using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier
{
    public class SupplierDto : BaseDto
    {
        public string Name { get; set; } = null!;
        [Required(ErrorMessageResourceName = "SupplierNameRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public string? WebsiteURL { get; set; }
        public string? VATNumber { get; set; }
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!; // SUP-0001
    }
}
