using System;
using Shared.DTOs.Base;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class InventoryCountDetailDto : BaseDto
    {
        public Guid ProductId { get; set; }
        public Guid InventoryCountId { get; set; }
        public decimal SystemQty { get; set; }
        public decimal ActualQty { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; }
        public string? Notes { get; set; }
    }
}
