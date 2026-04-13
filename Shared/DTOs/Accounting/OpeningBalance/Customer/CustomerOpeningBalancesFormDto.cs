using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Sales.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Customer
{
    public class CustomerOpeningBalancesFormDto
    {
        public IEnumerable<CustomerDto> Customers { get; set; } = new List<CustomerDto>();
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();

        public CustomerOpeningBalancesRequestDto OpeningBalancesRequest { get; set; } = new CustomerOpeningBalancesRequestDto();
    }
}
