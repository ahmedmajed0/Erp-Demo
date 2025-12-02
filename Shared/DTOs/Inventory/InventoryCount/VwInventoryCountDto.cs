using Common.Enumerations.Inventory;
using Common.Extensions;
using Resources;
using Resources.Enumerations;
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
        public Guid GainAccountId { get; set; }           
        public Guid LossAccountId { get; set; }           
        public DateTime CountDateUtc { get; set; }
        public string ReferenceCode { get; set; } = null!;  // #INV-25-0000

        [JsonIgnore] 
        public TimeZoneInfo? UserTimeZone { get; set; }
        public DateTime CountDateLocal => UserTimeZone != null ? TimeZoneInfo.ConvertTimeFromUtc(CountDateUtc, UserTimeZone) : CountDateUtc;
        public InventoryCountType Status { get; set; }
        public string StatusText => Status.GetLocalizedName(); 
        public string? Notes { get; set; }
        public Guid? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public string? ApprovedByEmail { get; set; }
        public string? ApprovedByPhoneNumber { get; set; }
        public DateTime? ApprovedDateUTC { get; set; }
        public DateTime? ApprovedDateLocal => ApprovedDateUTC.HasValue && UserTimeZone != null
            ? TimeZoneInfo.ConvertTimeFromUtc(ApprovedDateUTC.Value, UserTimeZone)
            : null;
        public bool IsDeleted { get; set; }

        // warehouse data
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public string WarehousesName =>
        ResourceManager.CurrentLanguage == Language.Arabic ? WarehouseNameAr : WarehouseNameEn;
        public Guid OrganizationId { get; set; }

        // gain account data
        public string GainAccountCode { get; set; } = null!;
        public string GainAccountNameAr { get; set; } = null!;
        public string GainAccountNameEn { get; set; } = null!;
        public string GainAccountName =>
        ResourceManager.CurrentLanguage == Language.Arabic ? GainAccountNameAr : GainAccountNameEn;

        // loss account data
        public string LossAccountCode { get; set; } = null!;
        public string LossAccountNameAr { get; set; } = null!;
        public string LossAccountNameEn { get; set; } = null!;
        public string LossAccountName =>
        ResourceManager.CurrentLanguage == Language.Arabic ? LossAccountNameAr : LossAccountNameEn;

    }
}
