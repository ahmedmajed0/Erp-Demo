using Common.Enumerations.Payment;
using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Base;
using Domains.Entities.Purchase.Supplier;

namespace Domains.Entities.Purchase.SupplierPayment
{
    public class TbSupplierPayment : BaseEntity 
    {
        public Guid SupplierId { get; set; }
        public Guid AccountId { get; set; }
        public string ReferenceCode { get; set; } = null!; // SPV-0001
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDateUtc { get; set; }
        public PaymentType Type { get; set; }
        public bool PayOldFirst { get; set; } = false;
        public string? Description { get; set; }

        //Relations
        public virtual TbSupplier? Supplier { get; set; }
        public virtual TbChartOfAccount? Account { get; set; }
        public virtual ICollection<TbSupplierPaymentItem> SupplierPaymentItems { get; set; } = new HashSet<TbSupplierPaymentItem>();
    }
}
