using Domains.Entities.Accounting.ChartOfAccount;
using Domains.Entities.Warehouse;
using Domains.Entities.Warehouse.WarehouseTransfer;
using Domains.Views.Accounting;
using Domains.Views.Warehouse.WarehouseTransfer;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Warehouse;
using Shared.DTOs.Warehouse.WarehouseTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
