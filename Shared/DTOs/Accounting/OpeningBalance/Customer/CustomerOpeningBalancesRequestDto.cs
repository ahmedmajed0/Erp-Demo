using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Customer
{
    public class CustomerOpeningBalancesRequestDto
    {
        public Guid OpeningBalanceAccountId { get; set; } 
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = null!;  
        public List<CustomerOpeningBalanceDto> Items { get; set; } = new();
    }
}
