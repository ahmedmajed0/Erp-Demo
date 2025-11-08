using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount
{
    public class ChartOfAccountFormDto
    {
        public ChartOfAccountFormDto()
        {
            Account = new ChartOfAccountDto();
            AllAccounts = new List<ChartOfAccountDto>();
        }
        public ChartOfAccountDto Account { get; set; }
        public IEnumerable<ChartOfAccountDto> AllAccounts { get; set; }
    }
}
