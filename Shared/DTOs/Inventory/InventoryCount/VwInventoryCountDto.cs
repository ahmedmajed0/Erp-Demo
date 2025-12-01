using Common.Enumerations.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class VwInventoryCountDto
    {
        public Guid InventoryCountId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid GainAccountId { get; set; }           // Revenue account for surplus quantities
        public Guid LossAccountId { get; set; }           // Cost account for shortage quantities
        public DateTime CountDateUtc { get; set; }                      // Inventory count date
                                                                        // Store user's timezone (set once when creating DTO)
        [JsonIgnore] // Don't send this to frontend
        public TimeZoneInfo? UserTimeZone { get; set; }
        public DateTime CountDateLocal => UserTimeZone != null
        ? TimeZoneInfo.ConvertTimeFromUtc(CountDateUtc, UserTimeZone)
    : CountDateUtc;
        public InventoryCountType Status { get; set; }
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }
        // warehouse data
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        // gain account data
        public string GainAccountCode { get; set; } = null!;
        public string GainAccountNameAr { get; set; } = null!;
        public string GainAccountNameEn { get; set; } = null!;

        // loss account data
        public string LossAccountCode { get; set; } = null!;
        public string LossAccountNameAr { get; set; } = null!;
        public string LossAccountNameEn { get; set; } = null!;
    }
}
