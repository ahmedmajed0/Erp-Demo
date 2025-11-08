using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Organization
{
    public class OrganizationSectorDto : BaseDto
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;

        [JsonIgnore]
        public string Name
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;
    }
}
