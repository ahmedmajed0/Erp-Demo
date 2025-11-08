using Resources;
using Resources.Enumerations;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse
{
    public class WarehouseDto : BaseDto
    {
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public string? Address { get; set; }
        public string? City { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid AccountId { get; set; }
        public string Name 
        => ResourceManager.CurrentLanguage == Language.Arabic ? NameAr : NameEn;
    }
}
