using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Supplier
{
    public class AdjustSupplierBalanceDto
    {
        public Guid SupplierId { get; set; }
        public decimal Amount { get; set; }
    }
}
