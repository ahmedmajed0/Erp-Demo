using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class VwPurchaseReturnDetailDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public DocumentStatus Status { get; set; }
        public InvoiceReturnStatus ReturnStatus { get; set; }
        public DateTime ReturnDate { get; set; }
        public string ReferenceCode { get; set; } = null!;
        public string? Reason { get; set; }
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal AvailableBalance { get; set; }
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

        // Computed
        public string StatusText => Status.GetLocalizedName();
        public string ReturnStatusText => ReturnStatus.GetLocalizedName();
    }
}
