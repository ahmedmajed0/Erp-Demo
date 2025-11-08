using Shared.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class TransferWithItemsDto
    {
        public TransferWithItemsDto()
        {
            WarehouseTransfer = new WarehouseTransferDto();
            Items = new List<WarehouseTransferItemDto>();
        }
        public WarehouseTransferDto WarehouseTransfer { get; set; }
        public List<WarehouseTransferItemDto> Items { get; set; }
    }
}
