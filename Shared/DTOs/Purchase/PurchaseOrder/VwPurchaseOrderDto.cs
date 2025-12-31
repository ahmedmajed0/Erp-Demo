using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class VwPurchaseOrderDto
    {
        public Guid PurchaseOrderId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid PaymentTermId { get; set; }
        public Guid WarehouseId { get; set; }
        public PurchaseType Type { get; set; } // Order or Invoice
        public PurchaseStatus Status { get; set; }
        public string StatusText => Status.GetLocalizedName();
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Description { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public bool IsDeleted { get; set; }

        // Supplier Info
        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string SupplierPhone { get; set; } = null!;
        public string SupplierEmail { get; set; } = null!;
        public string SupplierReferenceCode { get; set; } = null!;
    }
}
