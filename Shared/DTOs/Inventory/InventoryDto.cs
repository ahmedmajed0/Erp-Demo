using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class InventoryDto : BaseDto
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid OrganizationId { get; set; }
        public decimal AvailableQuantity { get; set; }
        public decimal OpeningBalance { get; set; }
    }
}
