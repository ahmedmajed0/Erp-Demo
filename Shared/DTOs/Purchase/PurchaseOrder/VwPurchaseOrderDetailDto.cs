using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class VwPurchaseOrderDetailDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public PurchaseOrderStatus Status { get; set; }
        public string StatusText => Status.GetLocalizedName();
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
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
        public string? SupplierPhone { get; set; }
        public string? SupplierEmail { get; set; }
        public string? SupplierVATNumber { get; set; }
        public string SupplierReferenceCode { get; set; } = null!;

        //Organization Info
        public string OrganizationName { get; set; } = null!;
        public string? OrganizationDistrict { get; set; }
        public string? CommercialRegistrationNo { get; set; }
        public string? OrganizationVATNumber { get; set; }
        public string? OrganizationImagePath { get; set; } 
    }
}
