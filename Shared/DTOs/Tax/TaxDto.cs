using Common.Enumerations.Tax;
using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Tax
{
    public class TaxDto : BaseDto
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public decimal Rate { get; set; }
        public TaxType Type { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid AccountId { get; set; }
        public string Title
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;
    }
}
