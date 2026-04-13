using Shared.DTOs.Reports.Operational.Customer;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;

namespace BL.Contracts.Services.Reports.Operational.Customer
{
    public interface ICustomerReportService
    {
        Task<SpCustomerBalanceReportKpiDto?> GetKPIsAsync();
        Task<PaginatedDataModel<SpCustomerBalanceReportDto>> GetPageAsync(BaseSearchCriteriaModel searchModel);
    }
}
