using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseReturn;
using Domains.Entities.Tax;

namespace Domains.Entities.Purchase.PurchaseInvoice
{
    public class TbPurchaseInvoiceItem : BaseEntity
    {
        public Guid PurchaseInvoiceId { get; set; }

        //Product Information
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public ProductType ProductType { get; set; }

        // Pricing 
        public decimal Quantity { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalPrice { get; set; }

        // Tax Information
        public Guid? TaxId { get; set; }
        public decimal TaxRate { get; set; }       
        public decimal TaxAmount { get; set; }  
        public bool IsTaxIncluded { get; set; } // Is the price tax-inclusive?

        // Discount 
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal DiscountAmount { get; set; }


        //Relations
        public virtual TbTax? Tax { get; set; }
        public virtual TbProduct? Product { get; set; }
        public virtual TbPurchaseInvoice? PurchaseInvoice { get; set; }
        public virtual ICollection<TbPurchaseReturnItem> PurchaseReturnItems { get; set; } = new HashSet<TbPurchaseReturnItem>();
    }
}
