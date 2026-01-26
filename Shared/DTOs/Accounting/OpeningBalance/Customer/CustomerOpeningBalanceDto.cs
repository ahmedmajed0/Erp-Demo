using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Customer
{
    public class CustomerOpeningBalanceDto
    {
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
    }
}
