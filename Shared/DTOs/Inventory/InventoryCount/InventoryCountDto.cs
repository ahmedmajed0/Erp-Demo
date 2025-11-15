using System;
using Common.Enumerations.Inventory;
using Shared.DTOs.Base;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class InventoryCountDto : BaseDto
    {
        public Guid WarehouseId { get; set; }
        public Guid GainAccountId { get; set; }
        public Guid LossAccountId { get; set; }
        public DateTime CountDate { get; set; }
        public InventoryCountType Status { get; set; }
        public string? Notes { get; set; }
    }
}
