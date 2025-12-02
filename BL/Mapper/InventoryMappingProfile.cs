using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Warehouse;
using Domains.Procedures.Inventory;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureInventoryMappings()
        {
            CreateMap<TbInventory, InventoryDto>().ReverseMap();
            CreateMap<VwWarehouseInventory, VwWarehouseInventoryDto>().ReverseMap();
            CreateMap<VwInventoryProduct, VwInventoryProductDto>().ReverseMap();
            CreateMap<TbInventoryTransaction, InventoryTransactionDto>().ReverseMap();
            CreateMap<VwInventoryTransaction, VwInventoryTransactionDto>().ReverseMap();
            CreateMap<SpGetInventoryTransaction, SpGetInventoryTransactionDto>().ReverseMap();

            CreateMap<TbInventoryCount, InventoryCountDto>().ReverseMap();
            CreateMap<VwInventoryCount, VwInventoryCountDto>().ReverseMap();
            CreateMap<VwInventoryCountDetail, VwInventoryCountDetailDto>().ReverseMap();
            CreateMap<TbInventoryCountDetail, InventoryCountDetailDto>().ReverseMap();
        }
    }
}
