using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.OpeningBalance.Account
{
    public class AccountOpeningBalancesFormDto
    {
        public IEnumerable<ChartOfAccountDto> Accounts { get; set; } = new List<ChartOfAccountDto>();
        public IEnumerable<ChartOfAccountDto> EquityAccounts { get; set; } = new List<ChartOfAccountDto>();

        public AccountOpeningBalancesRequestDto OpeningBalancesRequest { get; set; } = new AccountOpeningBalancesRequestDto();
    }
}
