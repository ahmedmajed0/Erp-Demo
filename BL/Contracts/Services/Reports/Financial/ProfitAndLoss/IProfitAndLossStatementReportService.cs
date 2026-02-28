using Shared.DTOs.Reports.Financial.ProfitAndLoss;
using Shared.DTOs.Reports.Financial.SearchDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Financial.ProfitAndLoss
{
    public interface IProfitAndLossStatementReportService
    {
        Task<SpProfitAndLossStatementDto?> GetStatementAsync(ProfitAndLossSearchDto searchDto);
    }
}
