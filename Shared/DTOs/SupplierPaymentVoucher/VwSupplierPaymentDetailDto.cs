using Common.Enumerations.Payment;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.SupplierPaymentVoucher
{
    public class VwSupplierPaymentDetailDto
    {
        // Voucher
        public Guid VoucherId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid AccountId { get; set; }
        public string ReferenceCode { get; set; } = null;
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType Type { get; set; }
        public bool IsDeleted { get; set; }
        public string? Description { get; set; }
        public bool PayOldFirst { get; set; }

        // Voucher Item
        public Guid VoucherItemId { get; set; }
        public Guid PurchaseInvoiceId { get; set; }
        public string InvoiceReferenceCode { get; set; } = null!;
        public decimal PaidAmount { get; set; }

        // Account
        public string AccountCode { get; set; } = null!;
        public string AccountNameAr { get; set; } = null!;
        public string AccountNameEn { get; set; } = null!;
        public string AccountName
        => ResourceManager.CurrentLanguage == Language.Arabic ? AccountNameAr : AccountNameEn;
    }
}
