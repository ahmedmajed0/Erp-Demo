using Common.Enumerations;
using Common.Enumerations.Payment;
using Common.Extensions;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Attachment;
using Shared.DTOs.Base;
using Shared.DTOs.Purchase.PurchaseInvoice;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesInvoice
{
    public class SalesInvoiceDto : BaseDto
    {
        // ===== Multi-Tenant =====
        public Guid OrganizationId { get; set; }
        // UI convenience field - not persisted to database
        public Guid? DefaultTaxId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [NotEmptyGuid(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        [Required(ErrorMessageResourceName = "CustomerRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid CustomerId { get; set; }

        // CustomerSnap shot data
        [ValidateNever]
        public string CustomerName { get; set; } = null!;
        [ValidateNever]
        public string? CustomerVATNumber { get; set; }

        public DocumentStatus Status { get; set; }
        [Required(ErrorMessageResourceName = "IssueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime IssueDate { get; set; }
        [Required(ErrorMessageResourceName = "DueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime DueDate { get; set; }
        [Required(ErrorMessageResourceName = "SupplyDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime SupplyDate { get; set; }
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;
        public Guid? ConvertedFromSalesQuoteId { get; set; }      // Link to original SQ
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

        public List<SalesInvoiceItemDto> Items { get; set; } = new List<SalesInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
