using Common.Enumerations.Purchase.PurchaseReturn;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class SalesReturnDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        public Guid OriginalInvoiceId { get; set; }
        [Required(ErrorMessageResourceName = "CustomerRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid CustomerId { get; set; }
        [Required(ErrorMessageResourceName = "WarehouseRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }

        // CustomerSnap shot data
        [ValidateNever]
        public string CustomerName { get; set; } = null!;
        [ValidateNever]
        public string? CustomerVATNumber { get; set; } 

        public InvoiceReturnStatus Status { get; set; }

        public DateTime ReturnDate { get; set; }
        public string ReferenceCode { get; set; } = null!; // PR-2024-001

        public string? Reason { get; set; } // سبب الإرجاع
        public string? Notes { get; set; }

        // المبالغ (كلها سالبة!)
        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        /// <summary>
        /// الرصيد المتاح من المرتجع والذي لم يتم تخصيصه بعد
        /// ينقص عند استخدامه في: (تسوية فواتير - استرداد نقدي - أي استخدام آخر)
        /// Available return credit balance that hasn't been allocated yet
        /// </summary>
        public decimal AvailableBalance { get; set; }
        public List<SalesReturnItemDto> Items { get; set; } = new List<SalesReturnItemDto>();
    }
}
