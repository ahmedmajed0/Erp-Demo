using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.PaymentTerm
{
    public class PaymentTermDto : BaseDto
    {
        public Guid OrganizationId { get; set; }
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public int DueAfterDays { get; set; }
        public string? Description { get; set; }
        public bool IsDefault { get; set; }
    }
}
