using Common.Enumerations.Organization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Resources;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Organization
{
    public class OrganizationDto : BaseDto
    {
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        [MinLength(3, ErrorMessageResourceName = "MinLengthError", ErrorMessageResourceType = typeof(ValidationResources))]
        [MaxLength(200, ErrorMessageResourceName = "OutOfMaxLength", ErrorMessageResourceType = typeof(ValidationResources))]
        public string Name { get; set; } = null!;
        //Relationships
        public Guid ClientId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid OrganizationSectorId { get; set; }
        [Required(ErrorMessageResourceName = "FieldRequired", ErrorMessageResourceType = typeof(ValidationResources))]
        public Guid OrganizationSizeId { get; set; }
        public OrganizationStatus OrganizationStatus { get; set; }
        public string? District { get; set; }
        public string? CommercialRegistrationNo { get; set; }
        public string? VATNumber { get; set; }
        public string? ImagePath { get; set; }
        public DateTime? FiscalYearStartDate { get; set; }
        public DateTime? LockDate { get; set; }
    }
}
