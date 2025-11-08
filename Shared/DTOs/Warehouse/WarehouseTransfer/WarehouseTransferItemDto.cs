using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class WarehouseTransferItemDto : BaseDto
    {
        public Guid TransferId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
    }
}
