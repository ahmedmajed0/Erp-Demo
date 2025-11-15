using Domains.Entities.Base;
using Domains.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Entities.Inventory.InventoryCount
{
    public class TbInventoryCountDetail : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid InventoryCountId { get; set; }
        public decimal SystemQty { get; set; }
        public decimal ActualQty { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalValue { get; set; } // Difference * UnitCost
        public string? Notes { get; set; }

        public virtual TbProduct? Product { get; set; }
        public virtual TbInventoryCount? InventoryCount { get; set; }
    }
}
