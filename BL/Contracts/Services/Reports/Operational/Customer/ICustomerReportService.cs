using Domains.Procedures.Reports.Operational.Customer;
using Shared.DTOs.Customer;
using Shared.DTOs.Reports.Operational.Customer;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Operational.Customer
{
    public interface ICustomerReportService
    {
        Task<SpCustomerBalanceReportKpiDto?> GetKPIsAsync();
        Task<PaginatedDataModel<SpCustomerBalanceReportDto>> GetPageAsync(BaseSearchCriteriaModel searchModel);
    }
}
