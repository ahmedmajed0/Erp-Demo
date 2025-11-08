using BL.Contracts.Services.Base;
using Domains.Entities.Accounting;
using Domains.Views.Accounting;
using Shared.DTOs.Accounting.ChartOfAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.ChartOfAccount
{
    public interface IVwChartOfAccountService 
    {
        Task<IEnumerable<VwChartOfAccountDto>> GetAllAsync(Guid organizationId);
    }
}
