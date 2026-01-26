using Shared.DTOs.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Supplier
{
    public class SupplierOpeningBalancesRequestDto
    {
        public Guid OpeningBalanceAccountId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;
        public List<SupplierOpeningBalanceDto> Items { get; set; } = new();
    }
}
