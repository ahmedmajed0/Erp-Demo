using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount.AccountTypeDtos
{
    public class AccountTypeGroupDto
    {
        public string Group { get; set; } = null!;
        public List<AccountTypeCategoryDto> Categories { get; set; } = new();
    }
}
