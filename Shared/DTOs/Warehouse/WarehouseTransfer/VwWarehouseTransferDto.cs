using Common.Enumerations.Transfer;
using Common.Extensions;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class VwWarehouseTransferDto
    {
        //Transfer data
        public Guid TransferId { get; set; }
        //public Guid OrganizationId { get; set; }
        public string TransferNumber { get; set; } = null!;
        public DateTime TransferDateUTC { get; set; }
        public bool IsDeleted { get; set; }
        public TransferStatus Status { get; set; }
        public string StatusText => Status.GetLocalizedName(); // ✅ computed property
        public DateTime CreatedDateUtc { get; set; }

        // source warehouse data
        public Guid SourceId { get; set; }
        public string SourceNameAr { get; set; } = null!;
        public string SourceNameEn { get; set; } = null!;
        public string SourceName
        => ResourceManager.CurrentLanguage == Language.Arabic ? SourceNameAr : SourceNameEn;

        // destination warehouse data
        public Guid DestinationId { get; set; }
        public string DestinationNameAr { get; set; } = null!;
        public string DestinationNameEn { get; set; } = null!;
        public string DestinationName
        => ResourceManager.CurrentLanguage == Language.Arabic ? DestinationNameAr : DestinationNameEn;

        // Created by user data
        public string CreatedByEmail { get; set; } = null!;


        // Store user's timezone (set once when creating DTO)
        [JsonIgnore] // Don't send this to frontend
        public TimeZoneInfo? UserTimeZone { get; set; }
        // Computed properties using user's timezone
        public DateTime TransferDateLocal => UserTimeZone != null
            ? TimeZoneInfo.ConvertTimeFromUtc(TransferDateUTC, UserTimeZone)
            : TransferDateUTC;
    }
}
