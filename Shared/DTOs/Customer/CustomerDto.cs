using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Customer
{
    public class CustomerDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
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
