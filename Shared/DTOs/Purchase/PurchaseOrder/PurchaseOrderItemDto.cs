using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Common.Enumerations.Tax;
using Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseOrder
{
    public class PurchaseOrderItemDto : BaseDto
    {
        // Foreign Keys 
        public Guid OrderId { get; set; }
        [Required(ErrorMessageResourceName = "ProductRequired", ErrorMessageResourceType = typeof(ValidationResources))]

        [NotEmptyGuid(ErrorMessageResourceName = "ProductRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid ProductId { get; set; }
        [ValidateNever]
        public string ProductName { get; set; } = null!;
        [ValidateNever]
        public string ProductCode { get; set; } = null!;
        [ValidateNever]
        public ProductType ProductType { get; set; }
        public Guid? TaxId { get; set; }

        // Pricing 
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(1,99999999999,ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public int Quantity { get; set; }
        public Guid UnitId { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, 99999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal UnitPrice { get; set; }
        [Range(0, 99999999999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal SubTotal { get; set; }
        [Range(0, 99999999999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TotalPrice { get; set; }

        // Tax Information

        public decimal TaxRate { get; set; }
        [Range(0, 99999999999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TaxAmount { get; set; }
        public TaxType TaxType { get; set; }
        public bool IsTaxIncluded { get; set; } = false; // Is the price tax-inclusive?

        // Discount 
        public decimal DiscountRate { get; set; } = 0;
        public DiscountType DiscountType { get; set; }
        [Range(0, 99999999999999999, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal DiscountAmount { get; set; }
    }
}
