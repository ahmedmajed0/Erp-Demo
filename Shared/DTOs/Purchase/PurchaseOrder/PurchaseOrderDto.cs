using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Extensions;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Attachment;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderDto : BaseDto
    {

        public Guid? PaymentTermId { get; set; }
        public Guid? DefaultTaxId { get; set; }         // UI convenience field - not persisted to database


        [Required(ErrorMessageResourceName = "SupplierRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid SupplierId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [NotEmptyGuid(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        public PurchaseOrderStatus Status { get; set; }
        public string StatusText  => Status.GetLocalizedName();

        [Required(ErrorMessageResourceName = "IssueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime IssueDate { get; set; } = DateTime.Now;
        [Required(ErrorMessageResourceName = "DueDateRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime DueDate { get; set; } = DateTime.Now;

        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        public List<PurchaseOrderItemDto> Items { get; set; } = new List<PurchaseOrderItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();
    }
}
