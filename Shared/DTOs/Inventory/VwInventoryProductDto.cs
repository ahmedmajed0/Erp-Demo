using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class VwInventoryProductDto
    {
        // Inventory fields
        public Guid InventoryId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal OpeningBalance { get; set; }
        public Guid OrganizationId { get; set; }
        public bool IsDeleted { get; set; }

        // Product fields
        public Guid ProductId { get; set; }
        public string ProductTitle { get; set; } = null!;
        public string? BarCode { get; set; }
        public decimal SalesPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ReorderPoint { get; set; }
        public bool IsService { get; set; }
    }
}
