using Shared.DTOs.Category;
using Shared.DTOs.Inventory;
using Shared.DTOs.Unit;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Product
{
    public class ProductFormDto
    {
        public ProductFormDto()
        {
            Product = new ProductDto();
            Units = new List<UnitDto>();
            Categories = new List<CategoryDto>();
            Warehouses = new List<WarehouseDto>();
            Inventories = new List<InventoryDto>();
        }
        public ProductDto Product { get; set; }
        public IEnumerable<UnitDto> Units { get; set; }
        public IEnumerable<CategoryDto> Categories { get; set; }
        public IEnumerable<WarehouseDto> Warehouses { get; set; }
        public List<InventoryDto> Inventories { get; set; }
    }
}
