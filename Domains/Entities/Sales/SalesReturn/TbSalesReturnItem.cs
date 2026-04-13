using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Sales.SalesInvoice;
using Domains.Entities.Tax;

namespace Domains.Entities.Sales.SalesReturn
{
    public class TbSalesReturnItem : BaseEntity
    {
        public Guid SalesReturnId { get; set; }
        public Guid OriginalInvoiceItemId { get; set; }
        public Guid ProductId { get; set; }
        public decimal ReturnedQuantity { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public ProductType ProductType { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        public decimal UnitPrice { get; set; } // The Actual price for sale 
        public decimal CostPerUnit { get; set; }//The actual cost for producing this item
        public Guid? TaxId { get; set; }
        public decimal TaxRate { get; set; }
        public bool IsTaxIncluded { get; set; }
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        public string? ReturnReason { get; set; }

        //Relations
        public virtual TbSalesReturn? SalesReturn { get; set; }
        public virtual TbSalesInvoiceItem? OriginalInvoiceItem { get; set; }
        public virtual TbProduct? Product { get; set; }
        public virtual TbTax? Tax { get; set; }
    }
}
