using Common.Enumerations.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount
{
    public class ChartOfAccountSearchDto
    {
        public string? AccountName { get; set; }
        public string? Code { get; set; }
        public AccountCategory AccountCategory { get; set; } // Assets / Liabilities / Equity / Revenue / Expenses
        public AccountNature AccountNature { get; set; }     // Debit / Credit
    }
}
