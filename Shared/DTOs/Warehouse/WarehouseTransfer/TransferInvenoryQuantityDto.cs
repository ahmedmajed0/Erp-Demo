using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class TransferInvenoryQuantityDto
    {
        public decimal SourceQuantity { get; set; }
        public decimal DestinationQuantity { get; set; }
    }
}
