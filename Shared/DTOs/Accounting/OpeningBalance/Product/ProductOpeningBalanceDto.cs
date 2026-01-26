using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Product
{
    public class ProductOpeningBalanceDto
    {
        public Guid WarehouseId { get; set; }
        public Guid ProductId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Amount { get; set; }
    }
}
