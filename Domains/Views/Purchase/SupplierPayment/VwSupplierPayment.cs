using Common.Enumerations.Payment;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Purchase.SupplierPayment
{
    public class VwSupplierPayment : IOrganizationScoped
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid SupplierId { get; set; }
        public Guid AccountId { get; set; }

        public string ReferenceCode { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDateUtc { get; set; }
        public PaymentType Type { get; set; }
        public bool IsDeleted { get; set; }

        public string? Description { get; set; }
        public bool PayOldFirst { get; set; }

        // Supplier info
        public string SupplierName { get; set; } = null!;
        public string SupplierReferenceCode { get; set; } = null!;

        // Account info
        public string AccountCode { get; set; } = null!;
        public string AccountNameAr { get; set; } = null!;
        public string AccountNameEn { get; set; } = null!;
    }
}
