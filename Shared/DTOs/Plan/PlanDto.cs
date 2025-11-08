using Common.Enumerations.Plan;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Package
{
    public class PlanDto : BaseDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [MinLength(3, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        [MaxLength(200, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string NameAr { get; set; } = null!;
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [MinLength(3, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        [MaxLength(200, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string NameEn { get; set; } = null!;
        public string? ElectronicInvoicing { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(minimum: 0, maximum: double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public int MaxUsesrsCount { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(minimum: 0, maximum: double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public int MaxWarehousesCount { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(minimum: 0, maximum: double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal MonthlyPrice { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [Range(minimum: 0, maximum: double.MaxValue, ErrorMessageResourceName = "PositiveRange", ErrorMessageResourceType = typeof(ValidationResources))]
        public decimal YearlyPrice { get; set; }
        public PlanType PlanType { get; set; }

        [JsonIgnore]
        public string Name
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;
    }
}
