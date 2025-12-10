using Common.Enumerations.Inventory;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Inventory.InventoryCount
{
    public class VwInventoryCount : IOrganizationScoped
    {
        public Guid InventoryCountId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid GainAccountId { get; set; }           // Revenue account for surplus quantities
        public Guid LossAccountId { get; set; }           // Cost account for shortage quantities
        public DateTime CountDateUtc { get; set; }                      // Inventory count date
        public string ReferenceCode { get; set; } = null!;  // #INV-25-0000
        public InventoryCountType Status { get; set; }
        public string? Notes { get; set; }
        public Guid? ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public string? ApprovedByEmail { get; set; }
        public string? ApprovedByPhoneNumber { get; set; }
        public DateTime? ApprovedDateUTC { get; set; }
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
