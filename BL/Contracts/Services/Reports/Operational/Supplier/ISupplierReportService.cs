using Shared.DTOs.Reports.Operational.Supplier;
using Shared.GeneralModels.PaginationModels;
using Shared.GeneralModels.SearchCriteriaModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Reports.Operational.Supplier
{
    public interface ISupplierReportService
    {
        Task<PaginatedDataModel<SpSupplierBalanceReportDto>> GetPageAsync(BaseSearchCriteriaModel searchModel);
        Task<SpSupplierBalanceReportKpiDto?> GetKpisAsync();
    }
}
