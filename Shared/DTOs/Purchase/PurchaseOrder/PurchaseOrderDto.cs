using Common.Enumerations.Purchase.PurchaseInvoice;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        public Guid PaymentTermId { get; set; }
        public Guid SupplierId { get; set; }
        public PurchaseType Type { get; set; } // Order or Invoice
        public PurchaseStatus Status { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }

        public List<PurchaseOrderItemDto> Items { get; set; } = new();
    }
}
