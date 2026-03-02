using Common.Enumerations.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Procedures.Reports.Financial.BalanceSheet
{
    public class SpBalanceSheet
    {
        public string Code { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string NameEn { get; set; } = null!;
        public AccountType? AccountType { get; set; }
        public AccountCategory AccountCategory { get; set; }
        public Guid? ParentId { get; set; }
        public bool IsPostingAccount { get; set; }
        public decimal Balance { get; set; }
    }
}
