using Shared.DTOs.Reports.Financial.BalanceSheet;
using Shared.DTOs.Reports.Financial.SearchDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Financial.BalanceSheet
{
    public interface IBalanceSheetService
    {
        Task<IEnumerable<SpBalanceSheetDto>> GetBalanceSheetAsync(BalanceSheetSearchDto searchDto);
    }
}
