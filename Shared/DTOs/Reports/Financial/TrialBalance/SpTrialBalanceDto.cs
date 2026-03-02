using Common.Enumerations.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Reports.Financial.TrialBalance
{
    public class SpTrialBalanceDto
    {
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public AccountCategory AccountCategory { get; set; }
        public AccountType? AccountType { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal Balance { get; set; }

        // للعرض في الـ UI
        public decimal DebitBalance => Balance > 0 ? Balance : 0;
        public decimal CreditBalance => Balance < 0 ? Math.Abs(Balance) : 0;
    }
}
