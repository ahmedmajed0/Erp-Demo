using Common.Enumerations.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Inventory
{
    public class SpGetInventoryTransaction
    {
        public Guid WarehouseId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid UnitId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductTitle { get; set; } = null!;
        public string? BarCode { get; set; }
        public string ReferenceCode { get; set; } = null!; // PO/SO/Invoice numbers
        public decimal RunningBalance { get; set; }
        public string WarehouseNameAr { get; set; } = null!;
        public string WarehouseNameEn { get; set; } = null!;
        public Guid InventoryTransactionId { get; set; }
        public InventoryTransactionType Type { get; set; }
        public decimal Quantity { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SalesPrice { get; set; }
        public decimal CostPerUnit { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDateUtc { get; set; }
        public Guid CreatedById { get; set; }
        public string CreatedByEmail { get; set; } = null!;
        public int TotalCount { get; set; }
    }
}
