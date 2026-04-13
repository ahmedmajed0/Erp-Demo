using Common.Enumerations.CommonEntities;
using Common.Enumerations.Product;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Sales.SalesReturn
{
    public class SalesReturnItemDto : BaseDto
    {
        public Guid SalesReturnId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid OriginalInvoiceItemId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid ProductId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal ReturnedQuantity { get; set; }
        [ValidateNever]
        public string ProductName { get; set; } = null!;
        [ValidateNever]
        public string ProductCode { get; set; } = null!;
        [ValidateNever]
        public ProductType ProductType { get; set; }
        public Guid UnitId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(0.01, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal UnitPrice { get; set; }
        public string UnitOfMeasure { get; set; } = null!;
        public decimal CostPerUnit { get; set; }

        public Guid? TaxId { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TaxRate { get; set; }
        public bool IsTaxIncluded { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal DiscountRate { get; set; }
        public DiscountType DiscountType { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal SubTotal { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TaxAmount { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal DiscountAmount { get; set; }
        [Range(0, double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal TotalPrice { get; set; }

        public string? ReturnReason { get; set; }
    }
}
