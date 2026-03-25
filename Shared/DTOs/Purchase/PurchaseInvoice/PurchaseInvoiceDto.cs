using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Extensions;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Attachment;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceDto : BaseDto
    {
        // UI convenience field - not persisted to database
        [ValidateNever]
        public Guid? PaymentTermId { get; set; }
        [ValidateNever]
        public Guid? DefaultTaxId { get; set; }


        [Required(ErrorMessageResourceName = "SupplierRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid SupplierId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [NotEmptyGuid(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        public DocumentStatus Status { get; set; }

        [Required(ErrorMessageResourceName = "IssueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime IssueDate { get; set; } = DateTime.Now;
        [Required(ErrorMessageResourceName = "DueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime DueDate { get; set; } = DateTime.Now;
        [Required(ErrorMessageResourceName = "SupplyDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime SupplyDate { get; set; } = DateTime.Now;

        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public PaymentStatus PaymentStatus { get; set; }


        //  Formatted Properties 
        public string StatusText => Status.GetLocalizedName();
        public string PaymentStatusText => PaymentStatus.GetLocalizedName();
        public string IssueDateFormatted => IssueDate.ToString("yyyy-MM-dd");
        public string DueDateFormatted => DueDate.ToString("yyyy-MM-dd");
        public string SupplyDateFormatted => SupplyDate.ToString("yyyy-MM-dd");

        public List<PurchaseInvoiceItemDto> Items { get; set; } = new List<PurchaseInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
