using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Tax;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturnItem : BaseEntity
    {
        public Guid PurchaseReturnId { get; set; }
        public Guid OriginalInvoiceItemId { get; set; }


        //Product Information
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public ProductType ProductType { get; set; }
        public string UnitOfMeasure { get; set; } = null!;



        // Tax Information
        public Guid? TaxId { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public bool IsTaxIncluded { get; set; }

        // Discount 
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal DiscountAmount { get; set; }

        // Pricing 
        public decimal ReturnedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalPrice { get; set; }
        public string? ReturnReason { get; set; }

        //Relations
        public virtual TbPurchaseReturn? PurchaseReturn { get; set; }
        public virtual TbPurchaseInvoiceItem? OriginalInvoiceItem { get; set; }
        public virtual TbProduct? Product { get; set; }
        public virtual TbTax? Tax { get; set; }
    }
}
