using Common.Enumerations.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount.AccountTypeDtos
{
    public class AccountTypeCategoryDto
    {
        public string Label { get; set; } = null!;
        public AccountCategory Category { get; set; }
        public List<AccountTypeItemDto> Types { get; set; } = new();
    }
}
