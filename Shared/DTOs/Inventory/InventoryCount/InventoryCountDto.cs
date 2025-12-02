using Common.Enumerations.Inventory;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System;
using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class InventoryCountDto : BaseDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        //[MinLength(2, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        //[MaxLength(50, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid WarehouseId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid GainAccountId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid LossAccountId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public DateTime CountDateUtc { get; set; } = DateTime.UtcNow;
        public InventoryCountType Status { get; set; }
        [MaxLength(2000, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string? Notes { get; set; }
        [ValidateNever]
        public string ReferenceCode { get; set; } = null!;  // #INV-25-0000
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedDateUTC { get; set; }
    }
}
