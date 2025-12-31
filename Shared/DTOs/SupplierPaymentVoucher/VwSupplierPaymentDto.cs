using Common.Enumerations.Payment;
using Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.SupplierPaymentVoucher
{
    public class VwSupplierPaymentDto
    {
        public Guid VoucherId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid SupplierId { get; set; }
        public Guid AccountId { get; set; }

        public string ReferenceCode { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType Type { get; set; }
        public string TypeText => Type.GetLocalizedName();
        public bool IsDeleted { get; set; }
        public DateTime CreatedDateUtc { get; set; }

        public string? Description { get; set; }
        public bool PayOldFirst { get; set; }

        // Supplier info
        public string SupplierName { get; set; } = null!;
        public string? SupplierPhone { get; set; }
        public string? SupplierEmail { get; set; }

        // Account info
        public string AccountCode { get; set; } = null!;
        public string AccountNameAr { get; set; } = null!;
        public string AccountNameEn { get; set; } = null!;
    }
}
