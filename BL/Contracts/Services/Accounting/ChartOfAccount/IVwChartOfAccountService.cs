using Shared.DTOs.Accounting.ChartOfAccount;

namespace BL.Contracts.Services.Accounting.ChartOfAccount
{
    public interface IVwChartOfAccountService
    {
        Task<IEnumerable<VwChartOfAccountDto>> GetAllAsync();
    }
}
