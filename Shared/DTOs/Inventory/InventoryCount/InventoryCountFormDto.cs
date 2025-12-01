using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Warehouse;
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
            Warehouses = new List<WarehouseDto>();
            Accounts = new List<ChartOfAccountDto>();
        }
        public InventoryCountDto InventoryCount { get; set; }
        public List<InventoryCountDetailDto> Items{ get; set; }
        public IEnumerable<WarehouseDto> Warehouses{ get; set; }
        public IEnumerable<ChartOfAccountDto> Accounts{ get; set; }
    }
}
