using Shared.DTOs.Reports.Financial.SearchDtos;
using Shared.DTOs.Reports.Financial.TrialBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Financial.TrialBalance
{
    public interface ITrialBalanceService
    {
        Task<IEnumerable<SpTrialBalanceDto>> GetTrialBalanceAsync(TrialBalanceSearchDto searchDto);
    }
}
