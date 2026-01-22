using Common.Enumerations.CustomerPaymentVoucher;
using Common.Enumerations.Payment;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.CustomerPaymentVoucher
{
    public class CustomerPaymentVoucherDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid CustomerId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid AccountId { get; set; }
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!; // SPV-0001
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, 99999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TotalAmount { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime PaymentDate { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public CustomerVoucherType Type { get; set; }
        public bool PayOldFirst { get; set; } = false;
        public string? Description { get; set; }

        public List<Guid> SalesInvoiceIds { get; set; } = new();
    }
}
