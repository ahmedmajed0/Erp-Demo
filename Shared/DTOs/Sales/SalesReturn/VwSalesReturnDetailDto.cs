using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseReturn;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class VwSalesReturnDetailDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid WarehouseId { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public string WarehouseName
        => ResourceManager.CurrentLanguage == Language.Arabic ? WarehouseNameAr : WarehouseNameEn;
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

        // Customer Info
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string? CustomerVATNumber { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string CustomerReferenceCode { get; set; } = null!;

        //Organization Info
        public string OrganizationName { get; set; } = null!;
        public string? OrganizationDistrict { get; set; }
        public string? CommercialRegistrationNo { get; set; }
        public string? OrganizationVATNumber { get; set; }
        public string OrganizationImagePath { get; set; } = null!;
    }
}
