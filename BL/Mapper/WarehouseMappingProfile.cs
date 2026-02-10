using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Domains.Views.Warehouse.WarehouseTransfer;
using Shared.DTOs.Warehouse;
using Shared.DTOs.Warehouse.WarehouseTransfer;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureWarehouseMappings()
        {
            CreateMap<TbWarehouse, WarehouseDto>().ReverseMap();
            CreateMap<TbWarehouseTransfer, WarehouseTransferDto>().ReverseMap();
            CreateMap<TbWarehouseTransferItem, WarehouseTransferItemDto>().ReverseMap();

            //Views Mappings
            CreateMap<VwWarehouseTransfer, VwWarehouseTransferDto>().ReverseMap();
        }
    }
}
