using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class VwInventoryCountDetailDto
    {
        public Guid Id { get; set; }
        public Guid InventoryCountId { get; set; }
        public decimal SystemQty { get; set; }
        public decimal ActualQty { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; } // Difference * UnitCost
        public string? Notes { get; set; }
        public bool IsDeleted { get; set; }

        // Product Data
        public Guid ProductId { get; set; }
        public string ProductTitle { get; set; } = null!;
        public string ProductBarCode { get; set; } = null!;

        //Unit Data
        public Guid UnitId { get; set; }
        public string UnitTitleAr { get; set; } = null!;
        public string UnitTitleEn { get; set; } = null!;
    }
}
