using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class InventoryCountFormDto
    {
        public InventoryCountFormDto()
        {
            InventoryCount = new InventoryCountDto();
            Items = new List<InventoryCountDetailDto>();
        }
        public InventoryCountDto InventoryCount { get; set; }
        public List<InventoryCountDetailDto> Items{ get; set; }
    }
}
