using Common.Enumerations.Payment;
using Common.Extensions;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.SupplierPayments
{
    public class VwSupplierPaymentDto
    {
        public Guid Id { get; set; }
        public Guid SupplierId { get; set; }
        public Guid AccountId { get; set; }

        public string ReferenceCode { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentType Type { get; set; }

        public string? Description { get; set; }
        public bool PayOldFirst { get; set; }

        // Supplier info
        public string SupplierName { get; set; } = null!;
        public string SupplierReferenceCode { get; set; } = null!;

        // Account info
        public string AccountCode { get; set; } = null!;
        public string AccountNameAr { get; set; } = null!;
        public string AccountNameEn { get; set; } = null!;


        //  Formatted Properties 
        public string PaymentDateFormatted => PaymentDate.ToString("yyyy-MM-dd");
        public string TypeText => Type.GetLocalizedName();
        public string AccountName
        => ResourceManager.CurrentLanguage == Language.Arabic ? AccountNameAr : AccountNameEn;
    }
}
