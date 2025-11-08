using Shared.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class WarehouseTransferFormDto
    {
        public WarehouseTransferFormDto()
        {
            WarehouseTransfer = new WarehouseTransferDto();
            Items = new List<WarehouseTransferItemDto>();
            Warehouses  = new List<WarehouseDto>();
            Products = new List<ProductDto>();
        }
        public WarehouseTransferDto WarehouseTransfer { get; set; }
        public List<WarehouseTransferItemDto> Items { get; set; }
        public IEnumerable<WarehouseDto> Warehouses { get; set; }
        public IEnumerable<ProductDto> Products { get; set; }
    }
}
