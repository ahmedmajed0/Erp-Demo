using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Tax
{
    public class TaxFormDto
    {
        public TaxFormDto()
        {
            Tax = new TaxDto();
            TaxesAccounts = new List<ChartOfAccountDto>();
        }

        public TaxDto Tax { get; set; }
        public List<ChartOfAccountDto> TaxesAccounts { get; set; }
    }
}
