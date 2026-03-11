using BL.Contracts.Services.Base;
using Domains.Entities.Accounting.ChartOfAccount;
using Shared.DTOs.Accounting.ChartOfAccount;

namespace BL.Contracts.Services.Accounting.ChartOfAccount
{
    public interface IChartOfAccountService : IBaseService<TbChartOfAccount, ChartOfAccountDto>
    {
        Task<bool> ArchieveAsync(Guid accountId);
        new Task<IEnumerable<ChartOfAccountDto>> GetAllAsync();
        Task<IEnumerable<ChartOfAccountDto>> GetTaxesAccountsAsync();
        Task<IEnumerable<ChartOfAccountDto>> GetArchiveHistoryAsync();
        Task<IEnumerable<ChartOfAccountDto>> SearchAsync(ChartOfAccountSearchDto searchDto);
        Task<string> GetNextAccountCodeAsync(Guid? parentId);
        Task<byte[]> ExportAccountsToExcelAsync();
        Task<bool> CreateDefaultIFRSAccountsAsync(Guid organizationId);
    }
}
