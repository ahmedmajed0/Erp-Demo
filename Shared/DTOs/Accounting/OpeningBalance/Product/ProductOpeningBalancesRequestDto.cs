using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Product
{
    public class ProductOpeningBalancesRequestDto
    {
        public Guid OpeningBalanceAccountId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;
        public List<ProductOpeningBalanceDto> Items { get; set; } = new();
    }
}
