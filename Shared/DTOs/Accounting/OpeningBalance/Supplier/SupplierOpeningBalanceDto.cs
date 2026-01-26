using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Supplier
{
    public class SupplierOpeningBalanceDto
    {
        public Guid SupplierId { get; set; }
        public decimal Amount { get; set; }
    }
}
