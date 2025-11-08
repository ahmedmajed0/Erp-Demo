using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class EditInventoryQuantityDto
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public decimal Quantity { get; set; }
    }
}
