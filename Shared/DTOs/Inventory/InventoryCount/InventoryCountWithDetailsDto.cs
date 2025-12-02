using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory.InventoryCount
{
    public class InventoryCountWithDetailsDto
    {
        public InventoryCountWithDetailsDto()
        {
            InventoryCount = new VwInventoryCountDto();
            Items = new List<VwInventoryCountDetailDto>();
        }
        public VwInventoryCountDto InventoryCount { get; set; }
        public IEnumerable<VwInventoryCountDetailDto> Items { get; set; }
    }
}
