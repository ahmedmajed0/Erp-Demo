using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Extensions;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Attachment;
using Shared.DTOs.Base;
using Shared.DTOs.Purchase.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        public Guid PaymentTermId { get; set; }

        // UI convenience field - not persisted to database
        public Guid? DefaultTaxId { get; set; }


        [Required(ErrorMessageResourceName = "SupplierRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid SupplierId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [NotEmptyGuid(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        public PurchaseType Type { get; set; } // Order or Invoice
        public PurchaseStatus Status { get; set; }
        public string StatusText => Status.GetLocalizedName();

        [Required(ErrorMessageResourceName = "IssueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime IssueDate { get; set; } = DateTime.Now;
        [Required(ErrorMessageResourceName = "DueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime DueDate { get; set; } = DateTime.Now;
        [Required(ErrorMessageResourceName = "SupplyDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime SupplyDate { get; set; } = DateTime.Now;

        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public string PaymentStatusText => PaymentStatus.GetLocalizedName();

        public List<PurchaseInvoiceItemDto> Items { get; set; } = new List<PurchaseInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
