using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Accounting.ChartOfAccount
{
    public interface IChartOfAccountService : IBaseService<TbChartOfAccount, ChartOfAccountDto>
    {
        Task<bool> SaveAsync(ChartOfAccountDto dto, Guid organizationId, Guid userId);
        Task<bool> ArchieveAsync(Guid accountId, Guid userId);
        Task<IEnumerable<ChartOfAccountDto>> GetAllAsync( Guid organizationId);
        Task<IEnumerable<ChartOfAccountDto>> GetArchiveHistoryAsync( Guid organizationId);
        Task<IEnumerable<ChartOfAccountDto>> SearchAsync(ChartOfAccountSearchDto searchDto, Guid organizationId);
        Task<string> GetNextAccountCodeAsync(Guid? parentId, Guid organizationId);
        Task<byte[]> ExportAccountsToExcelAsync(Guid orgainzationId);
        Task<bool> CreateDefaultIFRSAccountsAsync(Guid organizationId, Guid userId);
    }
}
