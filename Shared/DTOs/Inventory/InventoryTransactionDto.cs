using Common.Enumerations.Inventory;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Inventory
{
    public class InventoryTransactionDto : BaseDto
    {
        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }
        public InventoryTransactionType Type { get; set; } // Purchase, Sale, Adjustment, Transfer
        public decimal Quantity { get; set; }
        public decimal CostPerUnit { get; set; } // For COGS tracking
        public string ReferenceCode { get; set; } = null!; // PO/SO/Invoice numbers
        public decimal RunningBalance { get; set; }
    }
}
