using Common.Enumerations.Payment;
using Common.Extensions;
using Resources;
using Resources.Enumerations;

namespace Shared.DTOs.Purchase.SupplierPayments
{
    public class VwSupplierPaymentDetailDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string ReferenceCode { get; set; } = null;
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType Type { get; set; }
        public string? Description { get; set; }
        public bool PayOldFirst { get; set; }

        // Payment Item
        public Guid PaymentItemId { get; set; }
        public Guid PurchaseInvoiceId { get; set; }
        public string InvoiceReferenceCode { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public decimal PaidAmount { get; set; }

        // Account
        public string AccountCode { get; set; } = null!;
        public string AccountNameAr { get; set; } = null!;
        public string AccountNameEn { get; set; } = null!;

        // Supplier Info
        public string SupplierName { get; set; } = null!;
        public string SupplierReferenceCode { get; set; } = null!;

        //  Formatted Properties 
        public string DueDateFormatted => PaymentDate.ToString("yyyy-MM-dd");
        public string PaymentDateFormatted => PaymentDate.ToString("yyyy-MM-dd");
        public string TypeText => Type.GetLocalizedName();
        public string AccountName
        => ResourceManager.CurrentLanguage == Language.Arabic ? AccountNameAr : AccountNameEn;
    }
}
