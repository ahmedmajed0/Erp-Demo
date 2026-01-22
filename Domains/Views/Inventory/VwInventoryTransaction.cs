using Common.Enumerations.Inventory;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Inventory
{
    public class VwInventoryTransaction : IOrganizationScoped
    {
        public Guid WarehouseId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid ProductId { get; set; }
        public string Title { get; set; } = null!;
        public string? BarCode { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public Guid InventoryTransactionId { get; set; }
        public InventoryTransactionType Type { get; set; } 
        public decimal Quantity { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal CostPerUnit { get; set; }
        public decimal RunningBalance { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDateUtc { get; set; } 
        public Guid CreatedById { get; set; } 
        public string CreatedByEmail { get; set; } = null!;
    }
}
