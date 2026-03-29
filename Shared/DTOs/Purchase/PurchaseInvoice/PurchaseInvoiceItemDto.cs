using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Purchase.PurchaseInvoice
{
    public class PurchaseInvoiceItemDto : BaseDto
    {
        public Guid PurchaseInvoiceId { get; set; }
        [Required(ErrorMessageResourceName = "ProductRequired", ErrorMessageResourceType = typeof(ValidationResources))]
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
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal Quantity { get; set; }
        public Guid UnitId { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal UnitPrice { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal SubTotal { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TotalPrice { get; set; }

        // Tax Information
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TaxRate { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TaxAmount { get; set; }
        public bool IsTaxIncluded { get; set; } = false; // Is the price tax-inclusive?

        // Discount 
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal DiscountRate { get; set; } = 0;
        public DiscountType DiscountType { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal DiscountAmount { get; set; }
    }
}
