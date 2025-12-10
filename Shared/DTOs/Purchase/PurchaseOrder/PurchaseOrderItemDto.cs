using Common.Enumerations.CommonEntities;
using Common.Enumerations.Tax;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderItemDto : BaseDto
    {
        // Foreign Keys 
        public Guid InvoiceId { get; set; }
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid? TaxId { get; set; }

        // Pricing 
        public int Quantity { get; set; }
        public Guid UnitId { get; set; }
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
    }
}
