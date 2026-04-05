using Domains.Entities.Base;
using Domains.Entities.Purchase.PurchaseInvoice;

namespace Domains.Entities.Purchase.SupplierPayment
{
    public class TbSupplierPaymentItem : BaseEntity
    {
        public Guid PaymentId { get; set; }
        public Guid PurchaseInvoiceId { get; set; } 
        public decimal PaidAmount { get; set; }

        //Relations
        public virtual TbPurchaseInvoice? PurchaseInvoice { get; set; }
        public virtual TbSupplierPayment? SupplierPayment { get; set; }
    }
}
