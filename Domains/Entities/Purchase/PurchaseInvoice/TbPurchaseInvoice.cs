using Common.Enumerations;
using Common.Enumerations.Payment;
using Domains.Entities.Base;
using Domains.Entities.Purchase.Supplier;
using Domains.Entities.Purchase.SupplierPayment;
using Domains.Entities.Warehouse;

namespace Domains.Entities.Purchase.PurchaseInvoice
{
    public class TbPurchaseInvoice : BaseEntity 
    {
        public Guid WarehouseId { get; set; }
        public Guid SupplierId { get; set; }

        // SupplierSnap shot data
        public string SupplierName { get; set; } = null!;
        public string? SupplierVATNumber { get; set; }
        public DateTime IssueDateUtc { get; set; }
        public DateTime DueDateUtc { get; set; }
        public DateTime SupplyDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!;  
        public Guid? ConvertedFromPOId { get; set; }      // Link to original PO
        public string? Notes { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public decimal RemainingAmountToPay { get; set; }
        public DocumentStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; } 

        //Relations
        public virtual TbSupplier? Supplier { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual ICollection<TbPurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new HashSet<TbPurchaseInvoiceItem>();
        public virtual ICollection<TbSupplierPaymentItem> SupplierPaymentVoucherItems { get; set; } = new HashSet<TbSupplierPaymentItem>();
    }
}
