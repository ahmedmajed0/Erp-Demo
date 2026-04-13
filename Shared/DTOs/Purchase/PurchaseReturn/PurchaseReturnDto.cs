using Common.Enumerations;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Extensions;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class PurchaseReturnDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        public Guid OriginalInvoiceId { get; set; }
        [Required(ErrorMessageResourceName = "SupplierRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid SupplierId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        public DocumentStatus Status { get; set; }
        public InvoiceReturnStatus ReturnStatus { get; set; }

        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime ReturnDate { get; set; }
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;
        [ValidateNever]
        public string SupplierName { get; set; } = null!;

        public string? Reason { get; set; } 
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        /// <summary>
        /// The available return credit balance that has not yet been allocated.
        /// It decreases when used in: (invoice settlements, cash refunds, or any other usage).
        /// </summary>
        public decimal AvailableBalance { get; set; }

        //  Formatted Properties 
        public string StatusText => Status.GetLocalizedName();
        public string ReturnStatusText => ReturnStatus.GetLocalizedName();
        public string ReturnDateFormatted => ReturnDate.ToString("yyyy-MM-dd");
        public List<PurchaseReturnItemDto> Items { get; set; } = new List<PurchaseReturnItemDto>();
    }
}
