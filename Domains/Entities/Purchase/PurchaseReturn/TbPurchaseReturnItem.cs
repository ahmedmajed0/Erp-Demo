using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Common.Enumerations.Tax;
using Domains.Entities.Base;
using Domains.Entities.Product;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Entities.Tax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Purchase.PurchaseReturn
{
    public class TbPurchaseReturnItem : BaseEntity
    {
        // ═══════════════════════════════════════
        // Core Fields
        // ═══════════════════════════════════════
        public Guid PurchaseReturnId { get; set; }
        public Guid OriginalInvoiceItemId { get; set; }
        public Guid ProductId { get; set; }  // للـ performance

        // ═══════════════════════════════════════
        // Quantities
        // ═══════════════════════════════════════
        public int ReturnedQuantity { get; set; }

        // ═══════════════════════════════════════
        // Snapshot (وقت الإرجاع)
        // ═══════════════════════════════════════
        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public ProductType ProductType { get; set; }
        public string UnitOfMeasure { get; set; } = null!;

        // ═══════════════════════════════════════
        // Pricing (من الفاتورة الأصلية)
        // ═══════════════════════════════════════
        public decimal UnitPrice { get; set; }

        // ═══════════════════════════════════════
        // Tax (rates فقط للـ calculation)
        // ═══════════════════════════════════════
        public Guid TaxId { get; set; }
        public decimal TaxRate { get; set; }
        public TaxType TaxType { get; set; }
        public bool IsTaxIncluded { get; set; }

        // ═══════════════════════════════════════
        // Discount (rates only)
        // ═══════════════════════════════════════
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }

        // ═══════════════════════════════════════
        // Calculated Amounts
        // ═══════════════════════════════════════
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }

        // ═══════════════════════════════════════
        // Additional Info
        // ═══════════════════════════════════════
        public string? ReturnReason { get; set; }

        // ═══════════════════════════════════════
        // Relations
        // ═══════════════════════════════════════
        public virtual TbPurchaseReturn? PurchaseReturn { get; set; }
        public virtual TbPurchaseInvoiceItem? OriginalInvoiceItem { get; set; }
        public virtual TbProduct? Product { get; set; }
        public virtual TbTax? Tax { get; set; }
    }
}
