using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Accounting.ChartOfAccount
{
    public class ChartOfAccountIndexDto
    {
        public ChartOfAccountIndexDto()
        {
            AllAcoounts = new List<ChartOfAccountDto>();
            SearchModel = new ChartOfAccountSearchDto();
        }
        public IEnumerable<ChartOfAccountDto> AllAcoounts { get; set; }
        public ChartOfAccountSearchDto SearchModel { get; set; }
    }
}
