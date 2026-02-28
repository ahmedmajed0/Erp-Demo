using Common.Enumerations.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount.AccountTypeDtos
{
    public class AccountTypeItemDto
    {
        public AccountType Value { get; set; }
        public string Label { get; set; } = null!;

        public AccountTypeItemDto(AccountType value, string lbl)
        {
            Value = value; Label = lbl;
        }
    }
}
