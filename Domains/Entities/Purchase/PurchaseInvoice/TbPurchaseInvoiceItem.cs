using Common.Enumerations.CommonEntities;
using Common.Enumerations.Tax;
using Domains.Entities.Base;
using Domains.Entities.Organization;
using Domains.Entities.Product;
using Domains.Entities.Tax;
using Domains.Entities.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseInvoice
{
    public class TbPurchaseInvoiceItem : BaseEntity
    {
        // Foreign Keys 
        public Guid InvoiceId { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? TaxId { get; set; }

        // Pricing 
        public int Quantity { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalPrice { get; set; }

        // Tax Information
        public decimal TaxRate { get; set; }       
        public decimal TaxAmount { get; set; }  
        public TaxType TaxType { get; set; }   
        public bool IsTaxIncluded { get; set; } // Is the price tax-inclusive?

        // Discount 
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal DiscountAmount { get; set; }


        // Snapshots 
        public string ProductName { get; set; } = null!;
        public string? ProductSKU { get; set; }
        public string? ProductDescription { get; set; }

        //Relations
        public virtual TbTax? Tax { get; set; }
        public virtual TbProduct? Product { get; set; }
        public virtual TbWarehouse? Warehouse { get; set; }
        public virtual TbPurchaseInvoice? PurchaseInvoice { get; set; }
    }
}
