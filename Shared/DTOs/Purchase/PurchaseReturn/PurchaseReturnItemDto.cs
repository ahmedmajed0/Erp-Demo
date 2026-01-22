using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Common.Enumerations.Tax;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseReturn
{
    public class PurchaseReturnItemDto : BaseDto
    {
        public Guid PurchaseReturnId { get; set; }
        public Guid OriginalInvoiceItemId { get; set; }
        public Guid ProductId { get; set; }  // للـ performance

        public int ReturnedQuantity { get; set; }

        public string ProductName { get; set; } = null!;
        public string ProductCode { get; set; } = null!;
        public ProductType ProductType { get; set; }
        public Guid UnitId { get; set; }
        public string UnitOfMeasure { get; set; } = null!;

        public decimal UnitPrice { get; set; }

        public Guid TaxId { get; set; }
        public decimal TaxRate { get; set; }
        public TaxType TaxType { get; set; }
        public bool IsTaxIncluded { get; set; }

        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }

        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }

        // ═══════════════════════════════════════
        // Additional Info
        // ═══════════════════════════════════════
        public string? ReturnReason { get; set; }
    }
}
