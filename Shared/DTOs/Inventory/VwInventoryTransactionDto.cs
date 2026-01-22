using Common.Enumerations.Inventory;
using Resources;
using Resources.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class VwInventoryTransactionDto
    {
        public Guid WarehouseId { get; set; }
        public Guid ProductId { get; set; }
        public string Title { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; }
        public string? BarCode { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public string WarehousesName =>
        ResourceManager.CurrentLanguage == Language.Arabic ? WarehouseNameAr : WarehouseNameEn;
        public Guid InventoryTransactionId { get; set; }
        public InventoryTransactionType Type { get; set; }
        public decimal Quantity { get; set; }
        public decimal CostPerUnit { get; set; }
        public decimal RunningBalance { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public Guid CreatedById { get; set; } 
        public string CreatedByEmail { get; set; } = null!;
    }
}
