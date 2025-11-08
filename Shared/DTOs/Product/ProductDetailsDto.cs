using Shared.DTOs.Inventory;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Product
{
    public class ProductDetailsDto
    {
        public ProductDetailsDto()
        {
            Product = new VwProductDto();
            WarehouseInventories = new List<VwWarehouseInventoryDto>();
            InventoryTransactions = new List<VwInventoryTransactionDto>();
        }
        public VwProductDto Product { get; set; }
        public IEnumerable<VwWarehouseInventoryDto> WarehouseInventories { get; set; }
        public IEnumerable<VwInventoryTransactionDto> InventoryTransactions { get; set; }
    }
}
